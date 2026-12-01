namespace Zentin.Payment.Application.Contracts.IntegrationEvents
{
    public static class IntegrationEventTopics
    {
        public const string PayOrderPaid = "zentin.payorder.paid";
        public const string MchNotifyDispatch = "zentin.mchnotify.dispatch";
        public const string RefundOrderCreated = "zentin.refundorder.created";
        public const string RefundOrderSuccess = "zentin.refundorder.success";
        public const string RefundOrderFailed = "zentin.refundorder.failed";
        public const string TransferOrderSuccess = "zentin.transferorder.success";
    }

    public sealed record PayOrderPaidIntegrationEvent(
        string PayOrderId,
        string MchNo,
        long Amount,
        DateTime OccurredOnUtc);

    /// <summary>
    /// Dispatch one merchant notify attempt; retry messages carry a CAP delay.
    /// </summary>
    public sealed record MchNotifyDispatchIntegrationEvent(long NotifyId);

    public sealed record TransferOrderSuccessIntegrationEvent(
        string TransferId,
        string MchNo,
        long Amount,
        DateTime OccurredOnUtc);
}