using MediatR;

namespace Zentin.Payment.Application.Commands.RefundOrders
{
    public sealed record CloseRefundOrderCommand(string RefundOrderId) : IRequest;
}