using DotNetCore.CAP;
using Microsoft.Extensions.Logging;
using Zentin.Payment.Application.Contracts.IntegrationEvents;
using Zentin.Payment.Application.Services;
using Zentin.Payment.Domain.Abstractions;
using Zentin.Payment.Domain.Entities.Notify;
using Zentin.Payment.Domain.Enums;
using Zentin.Payment.Domain.IRepositories;

namespace Zentin.Payment.Application.Consumers
{
    /// <summary>
    /// Creates a merchant notify record when a refund succeeds or fails.
    /// Ported from donor PayMchNotifyService.RefundOrderNotifyAsync (failure also notifies: RefundOrderController.cs:259).
    /// </summary>
    public sealed class RefundOrderNotifyConsumer
    {
        private readonly IRefundOrderRepository _refundOrderRepository;
        private readonly IMchNotifyRecordRepository _mchNotifyRecordRepository;
        private readonly IMchAppRepository _mchAppRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<RefundOrderNotifyConsumer> _logger;

        public RefundOrderNotifyConsumer(
            IRefundOrderRepository refundOrderRepository,
            IMchNotifyRecordRepository mchNotifyRecordRepository,
            IMchAppRepository mchAppRepository,
            IUnitOfWork unitOfWork,
            ILogger<RefundOrderNotifyConsumer> logger)
        {
            _refundOrderRepository = refundOrderRepository;
            _mchNotifyRecordRepository = mchNotifyRecordRepository;
            _mchAppRepository = mchAppRepository;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        [CapSubscribe(IntegrationEventTopics.RefundOrderSuccess)]
        public Task HandleSuccessAsync(RefundOrderSuccessIntegrationEvent @event, CancellationToken cancellationToken = default)
            => CreateNotifyAsync(@event.RefundOrderId, cancellationToken);

        [CapSubscribe(IntegrationEventTopics.RefundOrderFailed)]
        public Task HandleFailedAsync(RefundOrderFailedIntegrationEvent @event, CancellationToken cancellationToken = default)
            => CreateNotifyAsync(@event.RefundOrderId, cancellationToken);

        private async Task CreateNotifyAsync(string refundOrderId, CancellationToken cancellationToken)
        {
            var refund = await _refundOrderRepository.GetByIdAsync(refundOrderId, cancellationToken);
            if (refund == null || string.IsNullOrWhiteSpace(refund.NotifyUrl))
                return;

            var existing = await _mchNotifyRecordRepository.GetByOrderAsync(
                refund.RefundOrderId, (int)NotifyOrderType.Refund, cancellationToken);
            if (existing != null)
            {
                _logger.LogInformation("Notify record already exists, skipping: {OrderId}", refund.RefundOrderId);
                return;
            }

            var mchApp = await _mchAppRepository.GetByMchNoAndAppIdAsync(refund.MchNo, refund.AppId, cancellationToken)
                ?? throw new KeyNotFoundException($"Merchant app does not exist: {refund.MchNo}/{refund.AppId}");

            var body = MchNotifyPayloadBuilder.BuildSignedJsonBody(refund, mchApp.AppSecret);
            var record = MchNotifyRecord.Create(
                refund.RefundOrderId, NotifyOrderType.Refund, refund.MchRefundNo, refund.MchNo, refund.AppId,
                refund.NotifyUrl, "POST", "application/json", body, refund.AgentNo, refund.IsvNo);

            // Concurrent duplicates are covered by unique index Uni_OrderId_OrderType; exceptions are left to CAP retry, and reruns hit the dedup check above
            await _mchNotifyRecordRepository.AddAsync(record, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}