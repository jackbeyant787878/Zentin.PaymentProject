using MediatR;
using Zentin.Payment.Application.Dto;
using Zentin.Payment.Application.Mapping;
using Zentin.Payment.Domain.IRepositories;

namespace Zentin.Payment.Application.Queries.PayWays
{
    public sealed class GetPayWayQueryHandler(
        IPayWayRepository payWayRepository) : IRequestHandler<GetPayWayQuery, PayWayDto>
    {
        public async Task<PayWayDto> Handle(GetPayWayQuery request, CancellationToken cancellationToken)
        {
            var entity = await payWayRepository.GetByIdAsync(request.WayCode.ToUpperInvariant(), cancellationToken)
                ?? throw new KeyNotFoundException("Payment way not found");

            return entity.ToDto();
        }
    }
}