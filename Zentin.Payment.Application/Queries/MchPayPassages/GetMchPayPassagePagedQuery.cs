using MediatR;
using Zentin.Payment.Application.Contracts.Common;
using Zentin.Payment.Application.Dto;

namespace Zentin.Payment.Application.Queries.MchPayPassages
{
    public sealed record GetMchPayPassagePagedQuery : IRequest<PagedResult<MchPayPassageDto>>
    {
        public string? MchNo { get; init; }
        public string? AppId { get; init; }
        public string? IfCode { get; init; }
        public string? WayCode { get; init; }
        public bool? State { get; init; }
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 20;
        public string? SortField { get; init; }
        public string? SortOrder { get; init; }
    }
}