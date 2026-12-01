using MediatR;
using Zentin.Payment.Application.Contracts.Common;
using Zentin.Payment.Application.Dto;

namespace Zentin.Payment.Application.Queries.PayWays
{
    public sealed record GetPayWayPagedQuery : IRequest<PagedResult<PayWayDto>>
    {
        public string? WayCode { get; init; }
        public string? WayName { get; init; }
        public string? WayType { get; init; }
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 20;
        public string? SortField { get; init; }
        public string? SortOrder { get; init; }
    }
}