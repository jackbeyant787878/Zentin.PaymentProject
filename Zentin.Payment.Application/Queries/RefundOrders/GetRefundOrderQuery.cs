using MediatR;
using Zentin.Payment.Application.Dto;

namespace Zentin.Payment.Application.Queries.RefundOrders
{
    public sealed record GetRefundOrderQuery(string MchNo, string? RefundOrderId = null, string? MchRefundNo = null) : IRequest<RefundOrderDto>;
}