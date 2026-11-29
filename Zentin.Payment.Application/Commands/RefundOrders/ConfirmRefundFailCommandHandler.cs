using MediatR;
using Zentin.Payment.Domain.Abstractions;
using Zentin.Payment.Domain.IRepositories;

namespace Zentin.Payment.Application.Commands.RefundOrders
{
    public sealed class ConfirmRefundFailCommandHandler(
        IRefundOrderRepository refundOrderRepository,
        IUnitOfWork unitOfWork) : IRequestHandler<ConfirmRefundFailCommand>
    {
        public async Task Handle(ConfirmRefundFailCommand request, CancellationToken cancellationToken)
        {
            var refund = await refundOrderRepository.GetByIdAsync(request.RefundOrderId, cancellationToken)
                ?? throw new KeyNotFoundException($"Refund order does not exist: {request.RefundOrderId}");

            refund.MarkFailed(request.ErrCode, request.ErrMsg);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}