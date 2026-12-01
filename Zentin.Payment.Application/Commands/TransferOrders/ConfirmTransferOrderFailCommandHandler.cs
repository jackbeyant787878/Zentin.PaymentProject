using MediatR;
using Zentin.Payment.Domain.Abstractions;
using Zentin.Payment.Domain.IRepositories;

namespace Zentin.Payment.Application.Commands.TransferOrders
{
    public sealed class ConfirmTransferOrderFailCommandHandler(
        ITransferOrderRepository transferOrderRepository,
        IUnitOfWork unitOfWork) : IRequestHandler<ConfirmTransferOrderFailCommand>
    {
        public async Task Handle(ConfirmTransferOrderFailCommand request, CancellationToken cancellationToken)
        {
            var transfer = await transferOrderRepository.GetByIdAsync(request.TransferId, cancellationToken)
                ?? throw new KeyNotFoundException("Transfer order does not exist");

            transfer.MarkFailed(request.ErrCode, request.ErrMsg);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}