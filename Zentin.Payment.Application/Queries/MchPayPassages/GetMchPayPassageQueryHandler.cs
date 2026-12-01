using MediatR;
using Zentin.Payment.Application.Dto;
using Zentin.Payment.Application.Mapping;
using Zentin.Payment.Domain.IRepositories;

namespace Zentin.Payment.Application.Queries.MchPayPassages
{
    public sealed class GetMchPayPassageQueryHandler(
        IMchPayPassageRepository repository) : IRequestHandler<GetMchPayPassageQuery, MchPayPassageDto>
    {
        public async Task<MchPayPassageDto> Handle(GetMchPayPassageQuery request, CancellationToken cancellationToken)
        {
            var entity = await repository.GetByIdAsync(request.MchPayPassageId, cancellationToken)
                ?? throw new KeyNotFoundException("Payment passage not found");
            return entity.ToDto();
        }
    }
}