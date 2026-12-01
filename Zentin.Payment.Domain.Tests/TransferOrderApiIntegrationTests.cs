using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Zentin.Payment.Infrastructure.Data;

namespace Zentin.Payment.Infrastructure.Tests
{
    [TestClass]
    public sealed class TransferOrderApiIntegrationTests
    {
        private static WebApplicationFactory<Program> _factory = null!;
        private static HttpClient _client = null!;
        private static string _connectionString = null!;

        [ClassInitialize]
        public static async Task ClassInitialize(TestContext _)
        {
            _connectionString = $"Server=(localdb)\\mssqllocaldb;Database=ZentinTransferTest_{Guid.NewGuid():N};Integrated Security=true;TrustServerCertificate=true";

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

        private static object NewCreateBody(string? mchOrderNo = null, long amount = 10000, string notifyUrl = "https://merchant.example.com/notify",
            string mchNo = "M1001", string appId = "APP001", string accountNo = "6222021234567890") => new
            {
                mchNo,
                mchName = "Integration Test Merchant",
                appId,
                mchOrderNo = mchOrderNo ?? "MT-" + Guid.NewGuid().ToString("N"),
                ifCode = "wxpay",
                entryType = "BANK_CARD",
                amount,
                accountNo,
                notifyUrl,
                transferDesc = "Integration test transfer"
            };

        private static async Task<string> CreateTransferAsync(string? mchOrderNo = null, long amount = 10000,
            string mchNo = "M1001", string appId = "APP001")
        {
            var response = await _client.PostAsJsonAsync("/api/transferorders", NewCreateBody(mchOrderNo, amount, mchNo: mchNo, appId: appId));
            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
            using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            return doc.RootElement.GetProperty("transferId").GetString()!;
        }

        private static async Task<JsonElement> GetTransferAsync(string transferId, string mchNo = "M1001")
        {
            var response = await _client.GetAsync($"/api/transferorders/{transferId}?mchNo={mchNo}");
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            return JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement;
        }

        [TestMethod]
        public async Task Create_and_query_transfer_order()
        {
            var transferId = await CreateTransferAsync();

            var transfer = await GetTransferAsync(transferId);
            Assert.AreEqual(0, transfer.GetProperty("state").GetInt32());
            Assert.AreEqual("Integration Test Merchant", transfer.GetProperty("mchName").GetString());
            Assert.AreEqual(10000, transfer.GetProperty("amount").GetInt64());
        }

        [TestMethod]
        public async Task Duplicate_mch_order_no_is_rejected()
        {
            var mchOrderNo = "MT-" + Guid.NewGuid().ToString("N");
            await CreateTransferAsync(mchOrderNo);

            var duplicate = await _client.PostAsJsonAsync("/api/transferorders", NewCreateBody(mchOrderNo));

            Assert.AreEqual(HttpStatusCode.BadRequest, duplicate.StatusCode);
        }

        [TestMethod]
        public async Task Create_with_invalid_notify_url_is_rejected()
        {
            var response = await _client.PostAsJsonAsync("/api/transferorders", NewCreateBody(notifyUrl: "ftp://merchant.example.com/notify"));

            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [TestMethod]
        public async Task Create_with_zero_amount_is_rejected()
        {
            var response = await _client.PostAsJsonAsync("/api/transferorders", NewCreateBody(amount: 0));

            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [TestMethod]
        public async Task Query_by_mch_order_no_returns_transfer()
        {
            var mchOrderNo = "MT-" + Guid.NewGuid().ToString("N");
            var transferId = await CreateTransferAsync(mchOrderNo);

            var ok = await _client.GetAsync($"/api/transferorders/by-mchorderno?mchNo=M1001&mchOrderNo={mchOrderNo}");
            Assert.AreEqual(HttpStatusCode.OK, ok.StatusCode);
            using var doc = JsonDocument.Parse(await ok.Content.ReadAsStringAsync());
            Assert.AreEqual(transferId, doc.RootElement.GetProperty("transferId").GetString());
        }

        [TestMethod]
        public async Task Query_with_wrong_mch_no_returns_not_found()
        {
            var transferId = await CreateTransferAsync();

            var wrongMch = await _client.GetAsync($"/api/transferorders/{transferId}?mchNo=M9999");
            Assert.AreEqual(HttpStatusCode.NotFound, wrongMch.StatusCode);
        }

        [TestMethod]
        public async Task Confirm_success_updates_state_and_emits_event()
        {
            var transferId = await CreateTransferAsync();

            Assert.AreEqual(HttpStatusCode.NoContent,
                (await _client.PostAsJsonAsync($"/api/transferorders/{transferId}/confirm-success", new { channelOrderNo = "CH-T-001" })).StatusCode);

            var transfer = await GetTransferAsync(transferId);
            Assert.AreEqual(2, transfer.GetProperty("state").GetInt32());

            // Idempotent
            Assert.AreEqual(HttpStatusCode.NoContent,
                (await _client.PostAsJsonAsync($"/api/transferorders/{transferId}/confirm-success", new { channelOrderNo = "CH-T-002" })).StatusCode);
        }

        [TestMethod]
        public async Task Confirm_fail_updates_state()
        {
            var transferId = await CreateTransferAsync();

            Assert.AreEqual(HttpStatusCode.NoContent,
                (await _client.PostAsJsonAsync($"/api/transferorders/{transferId}/confirm-fail", new { errCode = "E01", errMsg = "Account frozen" })).StatusCode);

            var transfer = await GetTransferAsync(transferId);
            Assert.AreEqual(3, transfer.GetProperty("state").GetInt32());
            Assert.AreEqual("E01", transfer.GetProperty("errCode").GetString());

            // Idempotent
            Assert.AreEqual(HttpStatusCode.NoContent,
                (await _client.PostAsJsonAsync($"/api/transferorders/{transferId}/confirm-fail", new { errCode = "E02", errMsg = "Duplicate" })).StatusCode);
            var afterRetry = await GetTransferAsync(transferId);
            Assert.AreEqual("E01", afterRetry.GetProperty("errCode").GetString());
        }

        [TestMethod]
        public async Task Close_transfer_is_idempotent()
        {
            var transferId = await CreateTransferAsync();

            Assert.AreEqual(HttpStatusCode.NoContent, (await _client.PostAsync($"/api/transferorders/{transferId}/close?mchNo=M1001", null)).StatusCode);
            Assert.AreEqual(4, (await GetTransferAsync(transferId)).GetProperty("state").GetInt32());
            Assert.AreEqual(HttpStatusCode.NoContent, (await _client.PostAsync($"/api/transferorders/{transferId}/close?mchNo=M1001", null)).StatusCode);
        }
    }
}