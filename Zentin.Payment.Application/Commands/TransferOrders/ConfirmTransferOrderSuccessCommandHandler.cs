using MediatR;
using Zentin.Payment.Domain.Abstractions;
using Zentin.Payment.Domain.IRepositories;

namespace Zentin.Payment.Application.Commands.TransferOrders
{
    public sealed class ConfirmTransferOrderSuccessCommandHandler(
        ITransferOrderRepository transferOrderRepository,
        IUnitOfWork unitOfWork) : IRequestHandler<ConfirmTransferOrderSuccessCommand>
    {
        public async Task Handle(ConfirmTransferOrderSuccessCommand request, CancellationToken cancellationToken)
        {
            var transfer = await transferOrderRepository.GetByIdAsync(request.TransferId, cancellationToken)
                ?? throw new KeyNotFoundException("Transfer order does not exist");

            transfer.MarkSuccess();
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}