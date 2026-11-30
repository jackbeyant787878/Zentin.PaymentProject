using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Zentin.Payment.Infrastructure.Data;

namespace Zentin.Payment.Infrastructure.Tests
{
    [TestClass]
    public sealed class PayOrderApiIntegrationTests
    {
        private static WebApplicationFactory<Program> _factory = null!;
        private static HttpClient _client = null!;
        private static string _connectionString = null!;

        [ClassInitialize]
        public static async Task ClassInitialize(TestContext _)
        {
            _connectionString = $"Server=(localdb)\\mssqllocaldb;Database=ZentinPayOrderTest_{Guid.NewGuid():N};Integrated Security=true;TrustServerCertificate=true";

            var options = new DbContextOptionsBuilder<PaymentDbContext>().UseSqlServer(_connectionString).Options;
            await using (var db = new PaymentDbContext(options))
                await db.Database.MigrateAsync();

            _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
                builder.UseSetting("ConnectionStrings:DefaultConnection", _connectionString));
            _client = _factory.CreateClient();
        }

        [ClassCleanup]
        public static async Task ClassCleanup()
        {
            _client?.Dispose();
            if (_factory is not null) await _factory.DisposeAsync();

            var options = new DbContextOptionsBuilder<PaymentDbContext>().UseSqlServer(_connectionString).Options;
            await using var db = new PaymentDbContext(options);
            await db.Database.EnsureDeletedAsync();
        }

        private static object NewCreateBody(string mchOrderNo) => new
        {
            mchNo = "M1001",
            mchName = "Integration Test Merchant",
            appId = "APP001",
            mchOrderNo,
            wayCode = "WX_NATIVE",
            wayType = "WX",
            amount = 10000L,
            mchFeeRate = 0.0055m,
            subject = "Integration test product",
            body = "Integration test description",
            notifyUrl = "https://merchant.example.com/notify",
            expiredTime = DateTime.UtcNow.AddHours(1)
        };

        private static async Task<string> CreateOrderAsync(string mchOrderNo)
        {
            var response = await _client.PostAsJsonAsync("/api/payorders", NewCreateBody(mchOrderNo));
            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
            using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            return doc.RootElement.GetProperty("payOrderId").GetString()!;
        }

        [TestMethod]
        public async Task Golden_path_pays_order_and_writes_cap_outbox()
        {
            var payOrderId = await CreateOrderAsync("MO-" + Guid.NewGuid().ToString("N"));

            var paying = await _client.PostAsJsonAsync($"/api/payorders/{payOrderId}/paying", new { ifCode = "wxpay" });
            Assert.AreEqual(HttpStatusCode.NoContent, paying.StatusCode);

            var confirm = await _client.PostAsJsonAsync($"/api/payorders/{payOrderId}/confirm-success",
                new { channelOrderNo = "CH-" + Guid.NewGuid().ToString("N"), channelUser = "openid-test" });
            Assert.AreEqual(HttpStatusCode.NoContent, confirm.StatusCode);

            var get = await _client.GetAsync($"/api/payorders/{payOrderId}?mchNo=M1001");
            Assert.AreEqual(HttpStatusCode.OK, get.StatusCode);
            using var doc = JsonDocument.Parse(await get.Content.ReadAsStringAsync());
            Assert.AreEqual(2, doc.RootElement.GetProperty("state").GetInt32());
            Assert.AreEqual(55, doc.RootElement.GetProperty("mchFeeAmount").GetInt64());

            var options = new DbContextOptionsBuilder<PaymentDbContext>().UseSqlServer(_connectionString).Options;
            await using var db = new PaymentDbContext(options);
            var connection = db.Database.GetDbConnection();
            await connection.OpenAsync();
            await using var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM Cap.Published WHERE Name = 'zentin.payorder.paid' AND Content LIKE @id";
            var parameter = command.CreateParameter();
            parameter.ParameterName = "@id";
            parameter.Value = "%" + payOrderId + "%";
            command.Parameters.Add(parameter);
            var count = (int)(await command.ExecuteScalarAsync())!;
            Assert.AreEqual(1, count);
        }

        [TestMethod]
        public async Task Confirm_success_on_created_order_is_rejected()
        {
            var payOrderId = await CreateOrderAsync("MO-" + Guid.NewGuid().ToString("N"));

            var confirm = await _client.PostAsJsonAsync($"/api/payorders/{payOrderId}/confirm-success", new { channelOrderNo = "CH-X" });

            Assert.AreEqual(HttpStatusCode.BadRequest, confirm.StatusCode);
        }

        [TestMethod]
        public async Task Duplicate_mch_order_no_is_rejected()
        {
            var mchOrderNo = "MO-" + Guid.NewGuid().ToString("N");
            await CreateOrderAsync(mchOrderNo);

            var duplicate = await _client.PostAsJsonAsync("/api/payorders", NewCreateBody(mchOrderNo));

            Assert.AreEqual(HttpStatusCode.BadRequest, duplicate.StatusCode);
        }

        [TestMethod]
        public async Task Query_by_mch_order_no_returns_order()
        {
            var mchOrderNo = "MO-" + Guid.NewGuid().ToString("N");
            var payOrderId = await CreateOrderAsync(mchOrderNo);

            var response = await _client.GetAsync($"/api/payorders/by-mchorderno?mchNo=M1001&mchOrderNo={mchOrderNo}");

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            Assert.AreEqual(payOrderId, doc.RootElement.GetProperty("payOrderId").GetString());
        }

        [TestMethod]
        public async Task Query_with_wrong_mch_no_returns_not_found()
        {
            var payOrderId = await CreateOrderAsync("MO-" + Guid.NewGuid().ToString("N"));

            var response = await _client.GetAsync($"/api/payorders/{payOrderId}?mchNo=M9999");

            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        }

        [TestMethod]
        public async Task Close_by_mch_order_no_closes_order()
        {
            var mchOrderNo = "MO-" + Guid.NewGuid().ToString("N");
            await CreateOrderAsync(mchOrderNo);

            var close = await _client.PostAsJsonAsync("/api/payorders/close-by-mchorderno",
                new { mchNo = "M1001", mchOrderNo, reason = "merchant closed" });
            Assert.AreEqual(HttpStatusCode.NoContent, close.StatusCode);

            var get = await _client.GetAsync($"/api/payorders/by-mchorderno?mchNo=M1001&mchOrderNo={mchOrderNo}");
            using var doc = JsonDocument.Parse(await get.Content.ReadAsStringAsync());
            Assert.AreEqual(6, doc.RootElement.GetProperty("state").GetInt32());
        }

        [TestMethod]
        public async Task Close_with_wrong_mch_no_returns_not_found()
        {
            var payOrderId = await CreateOrderAsync("MO-" + Guid.NewGuid().ToString("N"));

            var close = await _client.PostAsJsonAsync($"/api/payorders/{payOrderId}/close?mchNo=M9999", new { });

            Assert.AreEqual(HttpStatusCode.NotFound, close.StatusCode);
        }

        [TestMethod]
        public async Task Create_without_notify_url_succeeds()
        {
            var body = new
            {
                mchNo = "M1001",
                mchName = "Integration Test Merchant",
                appId = "APP001",
                mchOrderNo = "MO-" + Guid.NewGuid().ToString("N"),
                wayCode = "WX_NATIVE",
                wayType = "WX",
                amount = 10000L,
                mchFeeRate = 0.0055m,
                subject = "Integration test product",
                body = "Integration test description"
            };

            var response = await _client.PostAsJsonAsync("/api/payorders", body);

            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
        }

        [TestMethod]
        public async Task Create_defaults_expiry_to_two_hours()
        {
            var before = DateTime.UtcNow;
            var body = new
            {
                mchNo = "M1001",
                mchName = "Integration Test Merchant",
                appId = "APP001",
                mchOrderNo = "MO-" + Guid.NewGuid().ToString("N"),
                wayCode = "WX_NATIVE",
                wayType = "WX",
                amount = 10000L,
                mchFeeRate = 0.0055m,
                subject = "Integration test product",
                body = "Integration test description"
            };
            var response = await _client.PostAsJsonAsync("/api/payorders", body);
            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
            using var created = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            var payOrderId = created.RootElement.GetProperty("payOrderId").GetString();

            var get = await _client.GetAsync($"/api/payorders/{payOrderId}?mchNo=M1001");
            using var doc = JsonDocument.Parse(await get.Content.ReadAsStringAsync());
            var expiredTime = doc.RootElement.GetProperty("expiredTime").GetDateTime();

            Assert.IsTrue(expiredTime >= before.AddHours(2).AddSeconds(-5));
            Assert.IsTrue(expiredTime <= DateTime.UtcNow.AddHours(2).AddSeconds(5));
        }

        [TestMethod]
        public async Task Create_rejects_invalid_return_url()
        {
            var body = new
            {
                mchNo = "M1001",
                mchName = "Integration Test Merchant",
                appId = "APP001",
                mchOrderNo = "MO-" + Guid.NewGuid().ToString("N"),
                wayCode = "WX_NATIVE",
                wayType = "WX",
                amount = 10000L,
                mchFeeRate = 0.0055m,
                subject = "Integration test product",
                body = "Integration test description",
                returnUrl = "ftp://merchant.example.com/return"
            };

            var response = await _client.PostAsJsonAsync("/api/payorders", body);

            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [TestMethod]
        public async Task Create_persists_optional_fields()
        {
            var mchOrderNo = "MO-" + Guid.NewGuid().ToString("N");
            var body = new
            {
                mchNo = "M1001",
                mchName = "Integration Test Merchant",
                appId = "APP001",
                mchOrderNo,
                wayCode = "WX_NATIVE",
                wayType = "WX",
                amount = 10000L,
                mchFeeRate = 0.0055m,
                subject = "Integration test product",
                body = "Integration test description",
                sellerRemark = "seller note",
                buyerRemark = "buyer note",
                qrcId = "QRC-001",
                divisionMode = 2,
                expiredSeconds = 600
            };

            var response = await _client.PostAsJsonAsync("/api/payorders", body);
            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
            using var created = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            var payOrderId = created.RootElement.GetProperty("payOrderId").GetString();

            var get = await _client.GetAsync($"/api/payorders/{payOrderId}?mchNo=M1001");
            using var doc = JsonDocument.Parse(await get.Content.ReadAsStringAsync());
            Assert.AreEqual("seller note", doc.RootElement.GetProperty("sellerRemark").GetString());
            Assert.AreEqual("buyer note", doc.RootElement.GetProperty("buyerRemark").GetString());
            Assert.AreEqual("QRC-001", doc.RootElement.GetProperty("qrcId").GetString());
            Assert.AreEqual(2, doc.RootElement.GetProperty("divisionMode").GetInt32());
            Assert.IsTrue(doc.RootElement.GetProperty("expiredTime").GetDateTime() <= DateTime.UtcNow.AddSeconds(605));
        }
    }
}