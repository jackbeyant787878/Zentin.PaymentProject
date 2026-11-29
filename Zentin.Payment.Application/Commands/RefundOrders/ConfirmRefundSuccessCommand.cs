using MediatR;

namespace Zentin.Payment.Application.Commands.RefundOrders
{
    public sealed record ConfirmRefundSuccessCommand(string RefundOrderId, string? ChannelOrderNo = null) : IRequest;
}