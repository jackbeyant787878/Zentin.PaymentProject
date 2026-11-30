using MediatR;
using Zentin.Payment.Application.Dto;

namespace Zentin.Payment.Application.Queries.PayOrders
{
    public sealed record GetPayOrderQuery(string MchNo, string? PayOrderId = null, string? MchOrderNo = null) : IRequest<PayOrderDto>;
}