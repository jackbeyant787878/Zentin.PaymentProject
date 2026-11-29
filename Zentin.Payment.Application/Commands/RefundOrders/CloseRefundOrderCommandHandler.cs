using MediatR;
using Zentin.Payment.Domain.Abstractions;
using Zentin.Payment.Domain.IRepositories;

namespace Zentin.Payment.Application.Commands.RefundOrders
{
    public sealed class CloseRefundOrderCommandHandler(
        IRefundOrderRepository refundOrderRepository,
        IUnitOfWork unitOfWork) : IRequestHandler<CloseRefundOrderCommand>
    {
        public async Task Handle(CloseRefundOrderCommand request, CancellationToken cancellationToken)
        {
            var refund = await refundOrderRepository.GetByIdAsync(request.RefundOrderId, cancellationToken)
                ?? throw new KeyNotFoundException($"Refund order does not exist: {request.RefundOrderId}");

            refund.Close();
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}