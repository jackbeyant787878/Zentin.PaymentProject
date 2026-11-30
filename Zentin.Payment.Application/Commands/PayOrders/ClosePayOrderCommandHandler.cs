using MediatR;
using Zentin.Payment.Domain.Abstractions;
using Zentin.Payment.Domain.Entities.Order;
using Zentin.Payment.Domain.IRepositories;

namespace Zentin.Payment.Application.Commands.PayOrders
{
    public sealed class ClosePayOrderCommandHandler(
        IPayOrderRepository payOrderRepository,
        IUnitOfWork unitOfWork) : IRequestHandler<ClosePayOrderCommand>
    {
        public async Task Handle(ClosePayOrderCommand request, CancellationToken cancellationToken)
        {
            // Donor CloseOrderController.cs:53-62: either-or lookup with mchNo isolation (PayOrderService.QueryMchOrderAsync:62-66)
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

            // Donor :64-67 state guard lives in the aggregate; channel close for paying orders deferred to B1 (ADR-0007)
            order.Close(request.Reason);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}