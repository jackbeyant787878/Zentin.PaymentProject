using MediatR;
using Zentin.Payment.Domain.Abstractions;
using Zentin.Payment.Domain.IRepositories;

namespace Zentin.Payment.Application.Commands.PayWays
{
    public sealed class DeletePayWayCommandHandler(
        IPayWayRepository payWayRepository,
        IUnitOfWork unitOfWork) : IRequestHandler<DeletePayWayCommand>
    {
        public async Task Handle(DeletePayWayCommand request, CancellationToken cancellationToken)
        {
            var entity = await payWayRepository.GetByIdAsync(request.WayCode.ToUpperInvariant(), cancellationToken)
                ?? throw new KeyNotFoundException("Payment way not found");

            // Donor PayWayController.cs:83-88: referential integrity check deferred (MchPayPassage/PayOrder not yet available)
            payWayRepository.Remove(entity);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}