using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Zentin.Payment.Application.Consumers;
using Zentin.Payment.Application.Contracts.IntegrationEvents;
using Zentin.Payment.Domain.Entities.Merchant;
using Zentin.Payment.Domain.Enums;
using Zentin.Payment.Infrastructure.Data;

namespace Zentin.Payment.Infrastructure.Tests
{
    [TestClass]
    public sealed class RefundOrderApiIntegrationTests
    {
        private static WebApplicationFactory<Program> _factory = null!;
        private static HttpClient _client = null!;
        private static string _connectionString = null!;

        [ClassInitialize]
        public static async Task ClassInitialize(TestContext _)
        {
            _connectionString = $"Server=(localdb)\\mssqllocaldb;Database=ZentinRefundTest_{Guid.NewGuid():N};Integrated Security=true;TrustServerCertificate=true";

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

        private static async Task<string> CreateOrderAsync(string mchNo = "M1001", string appId = "APP001")
        {
            var body = new
            {
                mchNo,
                mchName = "Refund Test Merchant",
                appId,
                mchOrderNo = "MO-" + Guid.NewGuid().ToString("N"),
                wayCode = "WX_NATIVE",
                wayType = "WX",
                amount = 10000L,
                mchFeeRate = 0.0055m,
                subject = "Refund test product",
                body = "Refund test description",
                notifyUrl = "https://merchant.example.com/notify",
                expiredTime = DateTime.UtcNow.AddHours(1)
            };
            var response = await _client.PostAsJsonAsync("/api/payorders", body);
            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
            using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            return doc.RootElement.GetProperty("payOrderId").GetString()!;
        }

        private static async Task<string> CreatePaidOrderAsync(string mchNo = "M1001", string appId = "APP001")
        {
            var payOrderId = await CreateOrderAsync(mchNo, appId);
            Assert.AreEqual(HttpStatusCode.NoContent,
                (await _client.PostAsJsonAsync($"/api/payorders/{payOrderId}/paying", new { ifCode = "wxpay" })).StatusCode);
            Assert.AreEqual(HttpStatusCode.NoContent,
                (await _client.PostAsJsonAsync($"/api/payorders/{payOrderId}/confirm-success", new { channelOrderNo = "CH-" + Guid.NewGuid().ToString("N") })).StatusCode);
            return payOrderId;
        }

        private static object NewRefundBody(string payOrderId, string mchRefundNo, long refundAmount = 4000,
            string mchNo = "M1001", string appId = "APP001", string? notifyUrl = null) => new
            {
                mchNo,
                appId,
                payOrderId,
                mchRefundNo,
                refundAmount,
                refundReason = "Integration test refund",
                notifyUrl
            };

        private static async Task<string> CreateRefundAsync(string payOrderId, string mchRefundNo, long refundAmount = 4000,
            string mchNo = "M1001", string appId = "APP001", string? notifyUrl = null)
        {
            var response = await _client.PostAsJsonAsync("/api/refundorders", NewRefundBody(payOrderId, mchRefundNo, refundAmount, mchNo, appId, notifyUrl));
            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
            using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            return doc.RootElement.GetProperty("refundOrderId").GetString()!;
        }

        private static async Task<JsonElement> GetRefundAsync(string refundOrderId, string mchNo = "M1001")
        {
            var response = await _client.GetAsync($"/api/refundorders/{refundOrderId}?mchNo={mchNo}");
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            return JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement;
        }

        private static async Task<JsonElement> GetPayOrderAsync(string payOrderId)
        {
            var response = await _client.GetAsync($"/api/payorders/{payOrderId}?mchNo=M1001");
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            return JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement;
        }

        private static async Task<int> CountOutboxAsync(string topic, string idFragment)
        {
            var options = new DbContextOptionsBuilder<PaymentDbContext>().UseSqlServer(_connectionString).Options;
            await using var db = new PaymentDbContext(options);
            var connection = db.Database.GetDbConnection();
            await connection.OpenAsync();
            await using var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM Cap.Published WHERE Name = @topic AND Content LIKE @id";
            var topicParameter = command.CreateParameter();
            topicParameter.ParameterName = "@topic";
            topicParameter.Value = topic;
            command.Parameters.Add(topicParameter);
            var idParameter = command.CreateParameter();
            idParameter.ParameterName = "@id";
            idParameter.Value = "%" + idFragment + "%";
            command.Parameters.Add(idParameter);
            return (int)(await command.ExecuteScalarAsync())!;
        }

        [TestMethod]
        public async Task Golden_path_refund_success_updates_pay_order_and_outbox()
        {
            var payOrderId = await CreatePaidOrderAsync();
            var mchRefundNo = "MR-" + Guid.NewGuid().ToString("N");
            var refundOrderId = await CreateRefundAsync(payOrderId, mchRefundNo);

            Assert.AreEqual(0, (await GetRefundAsync(refundOrderId)).GetProperty("state").GetInt32());
            Assert.AreEqual(1, await CountOutboxAsync("zentin.refundorder.created", refundOrderId));

            Assert.AreEqual(HttpStatusCode.NoContent,
                (await _client.PostAsJsonAsync($"/api/refundorders/{refundOrderId}/processing", new { channelOrderNo = "CH-R-1" })).StatusCode);
            Assert.AreEqual(HttpStatusCode.NoContent,
                (await _client.PostAsJsonAsync($"/api/refundorders/{refundOrderId}/confirm-success", new { channelOrderNo = "CH-R-FINAL" })).StatusCode);

            var refund = await GetRefundAsync(refundOrderId);
            Assert.AreEqual(2, refund.GetProperty("state").GetInt32());
            Assert.AreEqual("CH-R-FINAL", refund.GetProperty("channelOrderNo").GetString());

            var payOrder = await GetPayOrderAsync(payOrderId);
            Assert.AreEqual(4000, payOrder.GetProperty("refundAmount").GetInt64());
            Assert.AreEqual(1, payOrder.GetProperty("refundTimes").GetInt32());
            Assert.AreEqual(1, payOrder.GetProperty("refundState").GetInt32());
            Assert.AreEqual(55, payOrder.GetProperty("mchFeeAmount").GetInt64());
            Assert.AreEqual(2, payOrder.GetProperty("state").GetInt32());
            Assert.AreEqual(1, await CountOutboxAsync("zentin.refundorder.success", refundOrderId));

            // Duplicate callback idempotency: no repeated accumulation, no event re-emission
            Assert.AreEqual(HttpStatusCode.NoContent,
                (await _client.PostAsJsonAsync($"/api/refundorders/{refundOrderId}/confirm-success", new { channelOrderNo = "CH-R-AGAIN" })).StatusCode);
            var payOrderAfter = await GetPayOrderAsync(payOrderId);
            Assert.AreEqual(4000, payOrderAfter.GetProperty("refundAmount").GetInt64());
            Assert.AreEqual(1, payOrderAfter.GetProperty("refundTimes").GetInt32());
            Assert.AreEqual(1, await CountOutboxAsync("zentin.refundorder.success", refundOrderId));
        }

        [TestMethod]
        public async Task Refund_on_unpaid_order_is_rejected()
        {
            var payOrderId = await CreateOrderAsync();

            var response = await _client.PostAsJsonAsync("/api/refundorders", NewRefundBody(payOrderId, "MR-" + Guid.NewGuid().ToString("N")));

            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [TestMethod]
        public async Task Duplicate_mch_refund_no_is_rejected()
        {
            var payOrderId = await CreatePaidOrderAsync();
            var mchRefundNo = "MR-" + Guid.NewGuid().ToString("N");
            await CreateRefundAsync(payOrderId, mchRefundNo);

            var duplicate = await _client.PostAsJsonAsync("/api/refundorders", NewRefundBody(payOrderId, mchRefundNo, 1000));

            Assert.AreEqual(HttpStatusCode.BadRequest, duplicate.StatusCode);
        }

        [TestMethod]
        public async Task In_flight_refund_blocks_second_refund()
        {
            var payOrderId = await CreatePaidOrderAsync();
            await CreateRefundAsync(payOrderId, "MR-" + Guid.NewGuid().ToString("N"));

            var second = await _client.PostAsJsonAsync("/api/refundorders", NewRefundBody(payOrderId, "MR-" + Guid.NewGuid().ToString("N"), 1000));

            Assert.AreEqual(HttpStatusCode.BadRequest, second.StatusCode);
        }

        [TestMethod]
        public async Task Over_refund_is_rejected()
        {
            var payOrderId = await CreatePaidOrderAsync();

            var response = await _client.PostAsJsonAsync("/api/refundorders", NewRefundBody(payOrderId, "MR-" + Guid.NewGuid().ToString("N"), 10001));

            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [TestMethod]
        public async Task Full_refund_marks_order_refunded_and_blocks_more()
        {
            var payOrderId = await CreatePaidOrderAsync();
            var refundOrderId = await CreateRefundAsync(payOrderId, "MR-" + Guid.NewGuid().ToString("N"), 10000);
            await _client.PostAsJsonAsync($"/api/refundorders/{refundOrderId}/processing", new { channelOrderNo = "CH-R-1" });
            await _client.PostAsJsonAsync($"/api/refundorders/{refundOrderId}/confirm-success", new { });

            var payOrder = await GetPayOrderAsync(payOrderId);
            Assert.AreEqual(5, payOrder.GetProperty("state").GetInt32());
            Assert.AreEqual(2, payOrder.GetProperty("refundState").GetInt32());

            var more = await _client.PostAsJsonAsync("/api/refundorders", NewRefundBody(payOrderId, "MR-" + Guid.NewGuid().ToString("N"), 1));
            Assert.AreEqual(HttpStatusCode.BadRequest, more.StatusCode);
        }

        [TestMethod]
        public async Task Failed_refund_emits_event_and_allows_new_refund()
        {
            var payOrderId = await CreatePaidOrderAsync();
            var refundOrderId = await CreateRefundAsync(payOrderId, "MR-" + Guid.NewGuid().ToString("N"));
            await _client.PostAsJsonAsync($"/api/refundorders/{refundOrderId}/processing", new { channelOrderNo = "CH-R-1" });

            var fail = await _client.PostAsJsonAsync($"/api/refundorders/{refundOrderId}/confirm-fail", new { errCode = "E01", errMsg = "Channel rejected" });
            Assert.AreEqual(HttpStatusCode.NoContent, fail.StatusCode);

            var refund = await GetRefundAsync(refundOrderId);
            Assert.AreEqual(3, refund.GetProperty("state").GetInt32());
            Assert.AreEqual("E01", refund.GetProperty("errCode").GetString());
            Assert.AreEqual(1, await CountOutboxAsync("zentin.refundorder.failed", refundOrderId));

            var payOrder = await GetPayOrderAsync(payOrderId);
            Assert.AreEqual(0, payOrder.GetProperty("refundAmount").GetInt64());

            var retry = await CreateRefundAsync(payOrderId, "MR-" + Guid.NewGuid().ToString("N"));
            Assert.AreEqual(0, (await GetRefundAsync(retry)).GetProperty("state").GetInt32());
        }

        [TestMethod]
        public async Task Close_refund_is_idempotent()
        {
            var payOrderId = await CreatePaidOrderAsync();
            var refundOrderId = await CreateRefundAsync(payOrderId, "MR-" + Guid.NewGuid().ToString("N"));

            Assert.AreEqual(HttpStatusCode.NoContent, (await _client.PostAsync($"/api/refundorders/{refundOrderId}/close", null)).StatusCode);
            Assert.AreEqual(4, (await GetRefundAsync(refundOrderId)).GetProperty("state").GetInt32());
            Assert.AreEqual(HttpStatusCode.NoContent, (await _client.PostAsync($"/api/refundorders/{refundOrderId}/close", null)).StatusCode);
        }

        [TestMethod]
        public async Task Query_by_mch_refund_no_enforces_mch_isolation()
        {
            var payOrderId = await CreatePaidOrderAsync();
            var mchRefundNo = "MR-" + Guid.NewGuid().ToString("N");
            var refundOrderId = await CreateRefundAsync(payOrderId, mchRefundNo);

            var ok = await _client.GetAsync($"/api/refundorders/by-mchrefundno?mchNo=M1001&mchRefundNo={mchRefundNo}");
            Assert.AreEqual(HttpStatusCode.OK, ok.StatusCode);
            using var doc = JsonDocument.Parse(await ok.Content.ReadAsStringAsync());
            Assert.AreEqual(refundOrderId, doc.RootElement.GetProperty("refundOrderId").GetString());

            var wrongMch = await _client.GetAsync($"/api/refundorders/by-mchrefundno?mchNo=M9999&mchRefundNo={mchRefundNo}");
            Assert.AreEqual(HttpStatusCode.NotFound, wrongMch.StatusCode);
        }

        private static async Task SeedMerchantAndAppAsync(string mchNo, string appId)
        {
            using var scope = _factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<PaymentDbContext>();
            var mchInfo = MchInfo.Create(mchNo, "Refund Notify Merchant", "Refund Merchant", MchType.Normal, "Contact", "13800000000");
            mchInfo.AddApp(MchApp.Create(appId, "Refund Notify App", "test-secret-002", defaultFlag: 1));
            db.MchInfos.Add(mchInfo);
            await db.SaveChangesAsync();
        }

        private static async Task<int> CountRefundNotifyRecordsAsync(string refundOrderId)
        {
            var options = new DbContextOptionsBuilder<PaymentDbContext>().UseSqlServer(_connectionString).Options;
            await using var db = new PaymentDbContext(options);
            var connection = db.Database.GetDbConnection();
            await connection.OpenAsync();
            await using var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM MchNotifyRecord WHERE OrderId = @id AND OrderType = 2";
            var parameter = command.CreateParameter();
            parameter.ParameterName = "@id";
            parameter.Value = refundOrderId;
            command.Parameters.Add(parameter);
            return (int)(await command.ExecuteScalarAsync())!;
        }

        [TestMethod]
        public async Task Success_and_failed_events_create_refund_notify_records_once()
        {
            var mchNo = "RN-" + Guid.NewGuid().ToString("N")[..8];
            var appId = "APP-" + Guid.NewGuid().ToString("N")[..8];
            await SeedMerchantAndAppAsync(mchNo, appId);
            var payOrderId = await CreatePaidOrderAsync(mchNo, appId);
            var notifyUrl = "https://merchant.example.com/refund-notify";

            var successRefund = await CreateRefundAsync(payOrderId, "MR-" + Guid.NewGuid().ToString("N"), 3000, mchNo, appId, notifyUrl);
            await _client.PostAsJsonAsync($"/api/refundorders/{successRefund}/processing", new { channelOrderNo = "CH-R-1" });
            await _client.PostAsJsonAsync($"/api/refundorders/{successRefund}/confirm-success", new { });

            using (var scope = _factory.Services.CreateScope())
            {
                var consumer = scope.ServiceProvider.GetRequiredService<RefundOrderNotifyConsumer>();
                await consumer.HandleSuccessAsync(new RefundOrderSuccessIntegrationEvent(successRefund, payOrderId, 3000, DateTime.UtcNow));
                await consumer.HandleSuccessAsync(new RefundOrderSuccessIntegrationEvent(successRefund, payOrderId, 3000, DateTime.UtcNow));
            }
            Assert.AreEqual(1, await CountRefundNotifyRecordsAsync(successRefund));

            var failedRefund = await CreateRefundAsync(payOrderId, "MR-" + Guid.NewGuid().ToString("N"), 2000, mchNo, appId, notifyUrl);
            await _client.PostAsJsonAsync($"/api/refundorders/{failedRefund}/processing", new { channelOrderNo = "CH-R-2" });
            await _client.PostAsJsonAsync($"/api/refundorders/{failedRefund}/confirm-fail", new { errCode = "E01", errMsg = "Channel rejected" });

            using (var scope = _factory.Services.CreateScope())
            {
                var consumer = scope.ServiceProvider.GetRequiredService<RefundOrderNotifyConsumer>();
                await consumer.HandleFailedAsync(new RefundOrderFailedIntegrationEvent(failedRefund, payOrderId, 2000, "E01", "Channel rejected", DateTime.UtcNow));
            }
            Assert.AreEqual(1, await CountRefundNotifyRecordsAsync(failedRefund));

            var options = new DbContextOptionsBuilder<PaymentDbContext>().UseSqlServer(_connectionString).Options;
            await using var db = new PaymentDbContext(options);
            var record = await db.MchNotifyRecords.AsNoTracking().SingleAsync(r => r.OrderId == successRefund);
            StringAssert.Contains(record.ReqBody, "\"sign\"");
            StringAssert.Contains(record.ReqBody, successRefund);
            Assert.AreEqual(1, await CountOutboxAsync("zentin.mchnotify.dispatch", record.NotifyId.ToString()));
        }
    }
}