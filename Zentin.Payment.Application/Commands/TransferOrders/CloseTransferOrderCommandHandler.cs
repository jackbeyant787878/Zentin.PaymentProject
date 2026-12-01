using MediatR;
using Zentin.Payment.Domain.Abstractions;
using Zentin.Payment.Domain.Entities.Pay;
using Zentin.Payment.Domain.IRepositories;

namespace Zentin.Payment.Application.Commands.TransferOrders
{
    public sealed class CloseTransferOrderCommandHandler(
        ITransferOrderRepository transferOrderRepository,
        IUnitOfWork unitOfWork) : IRequestHandler<CloseTransferOrderCommand>
    {
        public async Task Handle(CloseTransferOrderCommand request, CancellationToken cancellationToken)
        {
            // Donor TransferOrderService.cs:33-38: either-or with mchNo isolation
            if (string.IsNullOrWhiteSpace(request.TransferId) && string.IsNullOrWhiteSpace(request.MchOrderNo))
                throw new InvalidOperationException("mchOrderNo and transferId cannot both be empty");

            TransferOrder? transfer;
            if (!string.IsNullOrWhiteSpace(request.TransferId))
            {
                transfer = await transferOrderRepository.GetByIdAsync(request.TransferId, cancellationToken);
                if (transfer != null && transfer.MchNo != request.MchNo)
                    throw new KeyNotFoundException("Transfer order does not exist");
            }
            else
            {
                transfer = await transferOrderRepository.GetByMchOrderNoAsync(request.MchNo, request.MchOrderNo!, cancellationToken);
            }

            if (transfer == null)
                throw new KeyNotFoundException("Transfer order does not exist");

            transfer.Close();
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}