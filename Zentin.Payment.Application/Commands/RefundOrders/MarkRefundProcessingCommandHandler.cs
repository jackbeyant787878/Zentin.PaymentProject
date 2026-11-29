using MediatR;
using Zentin.Payment.Domain.Abstractions;
using Zentin.Payment.Domain.IRepositories;

namespace Zentin.Payment.Application.Commands.RefundOrders
{
    public sealed class MarkRefundProcessingCommandHandler(
        IRefundOrderRepository refundOrderRepository,
        IUnitOfWork unitOfWork) : IRequestHandler<MarkRefundProcessingCommand>
    {
        public async Task Handle(MarkRefundProcessingCommand request, CancellationToken cancellationToken)
        {
            var refund = await refundOrderRepository.GetByIdAsync(request.RefundOrderId, cancellationToken)
                ?? throw new KeyNotFoundException($"Refund order does not exist: {request.RefundOrderId}");

            refund.MarkProcessing(request.ChannelOrderNo);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}