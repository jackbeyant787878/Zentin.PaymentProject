namespace Zentin.Payment.Application.Contracts.IntegrationEvents
{
    public sealed record RefundOrderCreatedIntegrationEvent(
        string RefundOrderId,
        string PayOrderId,
        long RefundAmount,
        DateTime OccurredOnUtc);

    public sealed record RefundOrderSuccessIntegrationEvent(
        string RefundOrderId,
        string PayOrderId,
        long RefundAmount,
        DateTime OccurredOnUtc);

    public sealed record RefundOrderFailedIntegrationEvent(
        string RefundOrderId,
        string PayOrderId,
        long RefundAmount,
        string ErrCode,
        string ErrMsg,
        DateTime OccurredOnUtc);
}