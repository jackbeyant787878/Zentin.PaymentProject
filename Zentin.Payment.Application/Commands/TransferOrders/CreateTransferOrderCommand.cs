using MediatR;
using Zentin.Payment.Application.Dto;

namespace Zentin.Payment.Application.Commands.TransferOrders
{
    public sealed record CreateTransferOrderCommand : IRequest<TransferOrderDto>
    {
        public string MchNo { get; init; } = string.Empty;
        public string MchName { get; init; } = string.Empty;
        public string AppId { get; init; } = string.Empty;
        public string MchOrderNo { get; init; } = string.Empty;
        public string IfCode { get; init; } = string.Empty;
        public string EntryType { get; init; } = string.Empty;
        public long Amount { get; init; }
        public string AccountNo { get; init; } = string.Empty;
        public string NotifyUrl { get; init; } = string.Empty;
        public string TransferDesc { get; init; } = string.Empty;
        public string? Currency { get; init; }
        public int MchType { get; init; } = 1;
        public string? AccountName { get; init; }
        public string? BankName { get; init; }
        public string? ClientIp { get; init; }
        public string? ChannelExtra { get; init; }
        public string? ExtParam { get; init; }
    }
}