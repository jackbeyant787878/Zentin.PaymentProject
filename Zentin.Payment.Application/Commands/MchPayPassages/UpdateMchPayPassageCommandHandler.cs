using MediatR;
using Zentin.Payment.Application.Dto;
using Zentin.Payment.Application.Mapping;
using Zentin.Payment.Domain.Abstractions;
using Zentin.Payment.Domain.IRepositories;

namespace Zentin.Payment.Application.Commands.MchPayPassages
{
    public sealed class UpdateMchPayPassageCommandHandler(
        IMchPayPassageRepository repository,
        IUnitOfWork unitOfWork) : IRequestHandler<UpdateMchPayPassageCommand, MchPayPassageDto>
    {
        public async Task<MchPayPassageDto> Handle(UpdateMchPayPassageCommand request, CancellationToken cancellationToken)
        {
            var entity = await repository.GetByIdAsync(request.MchPayPassageId, cancellationToken)
                ?? throw new KeyNotFoundException("Payment passage not found");

            if (request.Rate.HasValue)
                entity.UpdateRate(request.Rate.Value);
            if (request.RiskConfig is not null)
                entity.UpdateRiskConfig(request.RiskConfig);
            if (request.State.HasValue)
            {
                if (request.State.Value) entity.Enable(); else entity.Disable();
            }

            repository.Update(entity);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return entity.ToDto();
        }
    }
}