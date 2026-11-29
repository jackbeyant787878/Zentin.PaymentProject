using MediatR;
using Zentin.Payment.Domain.Abstractions;
using Zentin.Payment.Domain.IRepositories;
using static Zentin.Payment.Domain.Enums.Enums;

namespace Zentin.Payment.Application.Commands.RefundOrders
{
    public sealed class ConfirmRefundSuccessCommandHandler(
        IRefundOrderRepository refundOrderRepository,
        IPayOrderRepository payOrderRepository,
        IUnitOfWork unitOfWork) : IRequestHandler<ConfirmRefundSuccessCommand>
    {
        public async Task Handle(ConfirmRefundSuccessCommand request, CancellationToken cancellationToken)
        {
            var refund = await refundOrderRepository.GetByIdAsync(request.RefundOrderId, cancellationToken)
                ?? throw new KeyNotFoundException($"Refund order does not exist: {request.RefundOrderId}");

            var wasProcessing = refund.State == RefundOrderStatus.Processing;
            refund.MarkSuccess(request.ChannelOrderNo);

            // Write back to the pay order only on a real state transition; duplicate callbacks do not double-count (donor RefundOrderService.cs:173-176 returns false when not ING)
            if (wasProcessing)
            {
                var payOrder = await payOrderRepository.GetByIdAsync(refund.PayOrderId, cancellationToken)
                    ?? throw new KeyNotFoundException($"Pay order does not exist: {refund.PayOrderId}");
                // Donor RefundOrderService.cs:178-222: same transaction updates the refund order first, then the pay order; amount/count/fee updated only on success
                payOrder.RecordRefund(refund.RefundAmount, refund.RefundFeeAmount);
            }

            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}