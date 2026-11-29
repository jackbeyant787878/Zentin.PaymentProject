using MediatR;
using Zentin.Payment.Application.Dto;
using Zentin.Payment.Application.Mapping;
using Zentin.Payment.Domain.Entities.Order;
using Zentin.Payment.Domain.IRepositories;

namespace Zentin.Payment.Application.Queries.RefundOrders
{
    public sealed class GetRefundOrderQueryHandler(
        IRefundOrderRepository refundOrderRepository) : IRequestHandler<GetRefundOrderQuery, RefundOrderDto>
    {
        public async Task<RefundOrderDto> Handle(GetRefundOrderQuery request, CancellationToken cancellationToken)
        {
            // Donor QueryRefundOrderController.cs:41-46: either-or validation; mchNo isolation aligned with RefundOrderService.QueryMchOrderAsync:58-65
            if (string.IsNullOrWhiteSpace(request.RefundOrderId) && string.IsNullOrWhiteSpace(request.MchRefundNo))
                throw new InvalidOperationException("mchRefundNo and refundOrderId cannot both be empty");

            RefundOrder? refund;
            if (!string.IsNullOrWhiteSpace(request.RefundOrderId))
            {
                refund = await refundOrderRepository.GetByIdAsync(request.RefundOrderId, cancellationToken);
                if (refund != null && refund.MchNo != request.MchNo)
                    refund = null;
            }
            else
            {
                refund = await refundOrderRepository.GetByMchRefundNoAsync(request.MchNo, request.MchRefundNo!, cancellationToken);
            }

            if (refund == null)
                throw new KeyNotFoundException("Order does not exist");

            return refund.ToDto();
        }
    }
}