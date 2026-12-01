using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Zentin.Payment.Infrastructure.Data;

namespace Zentin.Payment.Infrastructure.Tests
{
    [TestClass]
    public sealed class PayWayApiIntegrationTests
    {
        private static WebApplicationFactory<Program> _factory = null!;
        private static HttpClient _client = null!;
        private static string _connectionString = null!;

        [ClassInitialize]
        public static async Task ClassInitialize(TestContext _)
        {
            _connectionString = $"Server=(localdb)\\mssqllocaldb;Database=ZentinPayWayTest_{Guid.NewGuid():N};Integrated Security=true;TrustServerCertificate=true";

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

        [TestMethod]
        public async Task Create_and_get_pay_way()
        {
            var createBody = new { wayCode = "ALI_JSAPI", wayName = "Alipay JSAPI", wayType = "ALIPAY" };
            var createResp = await _client.PostAsJsonAsync("/api/payways", createBody);
            Assert.AreEqual(HttpStatusCode.Created, createResp.StatusCode);

            using var doc = JsonDocument.Parse(await createResp.Content.ReadAsStringAsync());
            Assert.AreEqual("ALI_JSAPI", doc.RootElement.GetProperty("wayCode").GetString());

            var getResp = await _client.GetAsync("/api/payways/ALI_JSAPI");
            Assert.AreEqual(HttpStatusCode.OK, getResp.StatusCode);
        }

        [TestMethod]
        public async Task Duplicate_way_code_is_rejected()
        {
            await _client.PostAsJsonAsync("/api/payways", new { wayCode = "DUP_TEST", wayName = "Test", wayType = "WECHAT" });
            var dupResp = await _client.PostAsJsonAsync("/api/payways", new { wayCode = "DUP_TEST", wayName = "Test 2", wayType = "ALIPAY" });
            Assert.AreEqual(HttpStatusCode.BadRequest, dupResp.StatusCode);
        }

        [TestMethod]
        public async Task Update_pay_way_changes_fields()
        {
            await _client.PostAsJsonAsync("/api/payways", new { wayCode = "UPD_TEST", wayName = "Original", wayType = "WECHAT" });

            var updateResp = await _client.PutAsJsonAsync("/api/payways/UPD_TEST", new { wayName = "Updated", wayType = "ALIPAY", state = false });
            Assert.AreEqual(HttpStatusCode.OK, updateResp.StatusCode);

            var getResp = await _client.GetAsync("/api/payways/UPD_TEST");
            var doc = JsonDocument.Parse(await getResp.Content.ReadAsStringAsync()).RootElement;
            Assert.AreEqual("Updated", doc.GetProperty("wayName").GetString());
            Assert.AreEqual("ALIPAY", doc.GetProperty("wayType").GetString());
            Assert.IsFalse(doc.GetProperty("state").GetBoolean());
        }

        [TestMethod]
        public async Task Paged_query_returns_correct_page()
        {
            var prefix = "PAGED_" + Guid.NewGuid().ToString("N")[..4] + "_";
            for (var i = 0; i < 5; i++)
                await _client.PostAsJsonAsync("/api/payways", new { wayCode = $"{prefix}{i:D2}", wayName = $"Page Test {i}", wayType = "WECHAT" });

            var resp = await _client.GetAsync("/api/payways?pageNumber=1&pageSize=3&sortField=wayCode&sortOrder=asc");
            Assert.AreEqual(HttpStatusCode.OK, resp.StatusCode);

            var doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync()).RootElement;
            Assert.IsTrue(doc.GetProperty("totalCount").GetInt64() >= 5);
            Assert.AreEqual(3, doc.GetProperty("items").GetArrayLength());
        }

        [TestMethod]
        public async Task Delete_pay_way_removes_it()
        {
            await _client.PostAsJsonAsync("/api/payways", new { wayCode = "DEL_TEST", wayName = "To Delete", wayType = "WECHAT" });

            var delResp = await _client.DeleteAsync("/api/payways/DEL_TEST");
            Assert.AreEqual(HttpStatusCode.NoContent, delResp.StatusCode);

            var getResp = await _client.GetAsync("/api/payways/DEL_TEST");
            Assert.AreEqual(HttpStatusCode.NotFound, getResp.StatusCode);
        }
    }
}