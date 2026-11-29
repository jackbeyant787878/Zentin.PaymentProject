using MediatR;
using static Zentin.Payment.Domain.Enums.Enums;

namespace Zentin.Payment.Application.Commands.RefundOrders
{
    public sealed record CreateRefundOrderCommand : IRequest<CreateRefundOrderResult>
    {
        public required string MchNo { get; init; }
        public required string AppId { get; init; }
        public string? PayOrderId { get; init; }
        public string? MchOrderNo { get; init; }
        public required string MchRefundNo { get; init; }
        public required long RefundAmount { get; init; }
        public string Currency { get; init; } = "CNY";
        public required string RefundReason { get; init; }
        public string? NotifyUrl { get; init; }
        public string? ChannelExtra { get; init; }
        public string? ExtParam { get; init; }
        public string? ClientIp { get; init; }
    }

    public sealed record CreateRefundOrderResult(string RefundOrderId, RefundOrderStatus State);
}