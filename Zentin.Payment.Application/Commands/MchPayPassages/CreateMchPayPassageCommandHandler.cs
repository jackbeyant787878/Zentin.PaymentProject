using MediatR;
using Zentin.Payment.Application.Dto;
using Zentin.Payment.Application.Mapping;
using Zentin.Payment.Domain.Abstractions;
using Zentin.Payment.Domain.Entities.Pay;
using Zentin.Payment.Domain.IRepositories;

namespace Zentin.Payment.Application.Commands.MchPayPassages
{
    public sealed class CreateMchPayPassageCommandHandler(
        IMchPayPassageRepository repository,
        IUnitOfWork unitOfWork) : IRequestHandler<CreateMchPayPassageCommand, MchPayPassageDto>
    {
        public async Task<MchPayPassageDto> Handle(CreateMchPayPassageCommand request, CancellationToken cancellationToken)
        {
            // Donor: unique constraint (AppId, IfCode, WayCode)
            if (await repository.IsExistAsync(request.AppId, request.IfCode, request.WayCode, cancellationToken))
                throw new InvalidOperationException($"Payment passage already exists: {request.AppId}/{request.IfCode}/{request.WayCode}");

            var entity = MchPayPassage.Create(request.MchNo, request.AppId, request.IfCode, request.WayCode, request.Rate, request.RiskConfig, request.State);
            await repository.AddAsync(entity, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return entity.ToDto();
        }
    }
}