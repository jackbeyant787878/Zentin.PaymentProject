using MediatR;
using Zentin.Payment.Application.Dto;
using Zentin.Payment.Application.Mapping;
using Zentin.Payment.Domain.Entities.Order;
using Zentin.Payment.Domain.IRepositories;

namespace Zentin.Payment.Application.Queries.PayOrders
{
    public sealed class GetPayOrderQueryHandler(
        IPayOrderRepository payOrderRepository) : IRequestHandler<GetPayOrderQuery, PayOrderDto>
    {
        public async Task<PayOrderDto> Handle(GetPayOrderQuery request, CancellationToken cancellationToken)
        {
            // Donor QueryOrderController.cs:39-48: either-or validation; mchNo isolation aligned with PayOrderService.QueryMchOrderAsync:62-66
            if (string.IsNullOrWhiteSpace(request.PayOrderId) && string.IsNullOrWhiteSpace(request.MchOrderNo))
                throw new InvalidOperationException("mchOrderNo and payOrderId cannot both be empty");

            PayOrder? order;
            if (!string.IsNullOrWhiteSpace(request.PayOrderId))
            {
                order = await payOrderRepository.GetByIdAsync(request.PayOrderId, cancellationToken);
                if (order != null && order.MchNo != request.MchNo)
                    order = null;
            }
            else
            {
                order = await payOrderRepository.GetByMchOrderNoAsync(request.MchNo, request.MchOrderNo!, cancellationToken);
            }

            if (order == null)
                throw new KeyNotFoundException("Order does not exist");

            return order.ToDto();
        }
    }
}