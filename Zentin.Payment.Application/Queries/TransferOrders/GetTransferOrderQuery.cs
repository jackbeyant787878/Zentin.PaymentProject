using MediatR;
using Zentin.Payment.Application.Dto;

namespace Zentin.Payment.Application.Queries.TransferOrders
{
    public sealed record GetTransferOrderQuery(string MchNo, string? TransferId = null, string? MchOrderNo = null) : IRequest<TransferOrderDto>;
}