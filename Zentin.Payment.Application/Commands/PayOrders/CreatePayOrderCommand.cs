using MediatR;
using Zentin.Payment.Domain.Enums;

namespace Zentin.Payment.Application.Commands.PayOrders
{
    public sealed record CreatePayOrderCommand : IRequest<CreatePayOrderResult>
    {
        public required string MchNo { get; init; }
        public required string MchName { get; init; }
        public required string AppId { get; init; }
        public required string MchOrderNo { get; init; }
        public required string WayCode { get; init; }
        public required string WayType { get; init; }
        public required long Amount { get; init; }
        public required decimal MchFeeRate { get; init; }
        public required string Subject { get; init; }
        public required string Body { get; init; }
        // Donor UnifiedOrderRQ.cs:82: NotifyUrl is optional; protocol checked only when non-empty
        public string? NotifyUrl { get; init; }
        // Absolute expiry kept as an extension; donor takes relative seconds (UnifiedOrderRQ.cs:90-92)
        public DateTime? ExpiredTime { get; init; }
        public int? ExpiredSeconds { get; init; }
        public string? Currency { get; init; }
        public string? SellerRemark { get; init; }
        public string? BuyerRemark { get; init; }
        public string? QrcId { get; init; }
        public int? DivisionMode { get; init; }
        public long? StoreId { get; init; }
        public string? ClientIp { get; init; }
        public string? ExtParam { get; init; }
        public string? ReturnUrl { get; init; }
    }

    public sealed record CreatePayOrderResult(string PayOrderId, PayOrderStatus State);
}