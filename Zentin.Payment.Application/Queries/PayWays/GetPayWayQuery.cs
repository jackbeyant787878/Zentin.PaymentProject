using MediatR;
using Zentin.Payment.Application.Dto;

namespace Zentin.Payment.Application.Queries.PayWays
{
    public sealed record GetPayWayQuery(string WayCode) : IRequest<PayWayDto>;
}