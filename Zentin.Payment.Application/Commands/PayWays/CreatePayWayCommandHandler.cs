using MediatR;
using Zentin.Payment.Application.Dto;
using Zentin.Payment.Application.Mapping;
using Zentin.Payment.Domain.Abstractions;
using Zentin.Payment.Domain.Entities.Pay;
using Zentin.Payment.Domain.IRepositories;

namespace Zentin.Payment.Application.Commands.PayWays
{
    public sealed class CreatePayWayCommandHandler(
        IPayWayRepository payWayRepository,
        IUnitOfWork unitOfWork) : IRequestHandler<CreatePayWayCommand, PayWayDto>
    {
        public async Task<PayWayDto> Handle(CreatePayWayCommand request, CancellationToken cancellationToken)
        {
            // Donor PayWayService.cs:35: WayCode to upper
            if (await payWayRepository.IsExistWayCodeAsync(request.WayCode, cancellationToken))
                throw new InvalidOperationException($"Payment way code already exists: {request.WayCode}");

            var entity = PayWay.Create(request.WayCode.ToUpperInvariant(), request.WayName, request.WayType, request.State);
            await payWayRepository.AddAsync(entity, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return entity.ToDto();
        }
    }
}