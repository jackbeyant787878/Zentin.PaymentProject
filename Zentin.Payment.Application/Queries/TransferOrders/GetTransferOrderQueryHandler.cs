using MediatR;
using Zentin.Payment.Application.Dto;
using Zentin.Payment.Application.Mapping;
using Zentin.Payment.Domain.Entities.Pay;
using Zentin.Payment.Domain.IRepositories;

namespace Zentin.Payment.Application.Queries.TransferOrders
{
    public sealed class GetTransferOrderQueryHandler(
        ITransferOrderRepository transferOrderRepository) : IRequestHandler<GetTransferOrderQuery, TransferOrderDto>
    {
        public async Task<TransferOrderDto> Handle(GetTransferOrderQuery request, CancellationToken cancellationToken)
        {
            // Donor TransferOrderService.cs:33-38: either-or with mchNo isolation
            if (string.IsNullOrWhiteSpace(request.TransferId) && string.IsNullOrWhiteSpace(request.MchOrderNo))
                throw new InvalidOperationException("mchOrderNo and transferId cannot both be empty");

            TransferOrder? transfer;
            if (!string.IsNullOrWhiteSpace(request.TransferId))
            {
                transfer = await transferOrderRepository.GetByIdAsync(request.TransferId, cancellationToken);
                if (transfer != null && transfer.MchNo != request.MchNo)
                    transfer = null;
            }
            else
            {
                transfer = await transferOrderRepository.GetByMchOrderNoAsync(request.MchNo, request.MchOrderNo!, cancellationToken);
            }

            if (transfer == null)
                throw new KeyNotFoundException("Transfer order does not exist");

            return transfer.ToDto();
        }
    }
}