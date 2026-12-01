using MediatR;
using Zentin.Payment.Application.Dto;
using Zentin.Payment.Application.Mapping;
using Zentin.Payment.Domain.Abstractions;
using Zentin.Payment.Domain.IRepositories;

namespace Zentin.Payment.Application.Commands.PayWays
{
    public sealed class UpdatePayWayCommandHandler(
        IPayWayRepository payWayRepository,
        IUnitOfWork unitOfWork) : IRequestHandler<UpdatePayWayCommand, PayWayDto>
    {
        public async Task<PayWayDto> Handle(UpdatePayWayCommand request, CancellationToken cancellationToken)
        {
            var entity = await payWayRepository.GetByIdAsync(request.WayCode.ToUpperInvariant(), cancellationToken)
                ?? throw new KeyNotFoundException("Payment way not found");

            entity.UpdateInfo(request.WayName, request.WayType);
            if (request.State.HasValue)
            {
                if (request.State.Value)
                    entity.Enable();
                else
                    entity.Disable();
            }

            payWayRepository.Update(entity);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return entity.ToDto();
        }
    }
}