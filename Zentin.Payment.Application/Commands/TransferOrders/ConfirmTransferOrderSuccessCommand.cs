using MediatR;

namespace Zentin.Payment.Application.Commands.TransferOrders
{
    public sealed record ConfirmTransferOrderSuccessCommand(string TransferId, string ChannelOrderNo) : IRequest;
}