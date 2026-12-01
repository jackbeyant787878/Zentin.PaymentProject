using MediatR;

namespace Zentin.Payment.Application.Commands.TransferOrders
{
    public sealed record CloseTransferOrderCommand(string MchNo, string? TransferId = null, string? MchOrderNo = null) : IRequest;
}