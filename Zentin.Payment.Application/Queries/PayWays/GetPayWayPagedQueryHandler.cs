using MediatR;
using Zentin.Payment.Application.Contracts.Common;
using Zentin.Payment.Application.Dto;
using Zentin.Payment.Application.Mapping;
using Zentin.Payment.Domain.IRepositories;

namespace Zentin.Payment.Application.Queries.PayWays
{
    public sealed class GetPayWayPagedQueryHandler(
        IPayWayRepository payWayRepository) : IRequestHandler<GetPayWayPagedQuery, PagedResult<PayWayDto>>
    {
        public async Task<PagedResult<PayWayDto>> Handle(GetPayWayPagedQuery request, CancellationToken cancellationToken)
        {
            var result = await payWayRepository.GetPagedAsync(
                request.PageNumber, request.PageSize,
                request.WayCode, request.WayName, request.WayType,
                request.SortField, request.SortOrder,
                cancellationToken);

            return new PagedResult<PayWayDto>
            {
                TotalCount = result.TotalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                Items = result.Items.Select(e => e.ToDto()).ToList()
            };
        }
    }
}