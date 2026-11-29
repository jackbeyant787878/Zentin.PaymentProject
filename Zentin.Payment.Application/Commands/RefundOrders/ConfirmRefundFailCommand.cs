using MediatR;

namespace Zentin.Payment.Application.Commands.RefundOrders
{
    public sealed record ConfirmRefundFailCommand(string RefundOrderId, string ErrCode, string ErrMsg) : IRequest;
}