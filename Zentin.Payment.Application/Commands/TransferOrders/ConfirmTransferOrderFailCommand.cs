using MediatR;

namespace Zentin.Payment.Application.Commands.TransferOrders
{
    public sealed record ConfirmTransferOrderFailCommand(string TransferId, string ErrCode, string ErrMsg) : IRequest;
}