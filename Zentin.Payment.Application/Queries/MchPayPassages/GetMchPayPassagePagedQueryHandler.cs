using MediatR;
using Zentin.Payment.Application.Contracts.Common;
using Zentin.Payment.Application.Dto;
using Zentin.Payment.Application.Mapping;
using Zentin.Payment.Domain.IRepositories;

namespace Zentin.Payment.Application.Queries.MchPayPassages
{
    public sealed class GetMchPayPassagePagedQueryHandler(
        IMchPayPassageRepository repository) : IRequestHandler<GetMchPayPassagePagedQuery, PagedResult<MchPayPassageDto>>
    {
        public async Task<PagedResult<MchPayPassageDto>> Handle(GetMchPayPassagePagedQuery request, CancellationToken cancellationToken)
        {
            var result = await repository.GetPagedAsync(
                request.PageNumber, request.PageSize,
                request.MchNo, request.AppId, request.IfCode, request.WayCode, request.State,
                request.SortField, request.SortOrder,
                cancellationToken);

            return new PagedResult<MchPayPassageDto>
            {
                TotalCount = result.TotalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                Items = result.Items.Select(e => e.ToDto()).ToList()
            };
        }
    }
}