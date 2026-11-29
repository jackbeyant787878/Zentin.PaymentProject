using MediatR;

namespace Zentin.Payment.Application.Commands.RefundOrders
{
    public sealed record MarkRefundProcessingCommand(string RefundOrderId, string ChannelOrderNo) : IRequest;
}