using MediatR;
using Zentin.Payment.Domain.Abstractions;
using Zentin.Payment.Domain.Entities.Order;
using Zentin.Payment.Domain.Enums;
using Zentin.Payment.Domain.IRepositories;
using static Zentin.Payment.Domain.Enums.Enums;

namespace Zentin.Payment.Application.Commands.RefundOrders
{
    public sealed class CreateRefundOrderCommandHandler(
        IPayOrderRepository payOrderRepository,
        IRefundOrderRepository refundOrderRepository,
        IUnitOfWork unitOfWork) : IRequestHandler<CreateRefundOrderCommand, CreateRefundOrderResult>
    {
        public async Task<CreateRefundOrderResult> Handle(CreateRefundOrderCommand request, CancellationToken cancellationToken)
        {
            // Donor RefundOrderController.cs:71-75: order existence check (mchNo isolation, aligned with RefundOrderService.QueryMchOrderAsync:58-65)
            var payOrder = await FindPayOrderAsync(request, cancellationToken)
                ?? throw new KeyNotFoundException("Refund order does not exist");

            // Donor :77-107: validation order preserved as-is
            if (payOrder.State != PayOrderStatus.Success)
                throw new InvalidOperationException("Order state is incorrect, refund cannot be completed");
            if (payOrder.RefundState == RefundStatus.Full || payOrder.RefundAmount >= payOrder.Amount)
                throw new InvalidOperationException("Order has been fully refunded, this request failed");
            if (payOrder.RefundAmount + request.RefundAmount > payOrder.Amount)
                throw new InvalidOperationException("Requested amount exceeds the order's refundable balance, please check the refund amount");
            if (await refundOrderRepository.HasRefundingOrderAsync(payOrder.PayOrderId, cancellationToken))
                throw new InvalidOperationException("The pay order has an in-flight refund request, please retry later");

            var sumSuccessRefundAmount = await refundOrderRepository.SumSuccessRefundAmountAsync(payOrder.PayOrderId, cancellationToken);
            if (sumSuccessRefundAmount >= payOrder.Amount)
                throw new InvalidOperationException("Refund orders have already covered the full order refund, this request failed");
            if (sumSuccessRefundAmount + request.RefundAmount > payOrder.Amount)
                throw new InvalidOperationException("Requested amount exceeds the order's refundable balance, please check the refund amount");

            // Donor :113-116: merchant refund number dedup; DB unique index UniMchNoMchRefundNo covers the concurrency window
            if (await refundOrderRepository.IsExistByMchRefundNoAsync(request.MchNo, request.MchRefundNo, cancellationToken))
                throw new InvalidOperationException($"Merchant refund order number [{request.MchRefundNo}] already exists");

            // Donor SeqUtil.cs:9,39-43: refund order number = "R" + snowflake ID
            var refundOrderId = "R" + SnowflakeIdGenerator.GetSnowflakeId();
            var refund = RefundOrder.Create(
                refundOrderId, payOrder.PayOrderId, payOrder.MchNo, payOrder.MchName, request.AppId,
                request.MchRefundNo, payOrder.WayCode, payOrder.WayType, payOrder.IfCode,
                payOrder.Amount, request.RefundAmount, 0, request.RefundReason,
                notifyUrl: request.NotifyUrl, currency: request.Currency, mchType: payOrder.MchType,
                clientIp: request.ClientIp, channelExtra: request.ChannelExtra,
                // Donor :226: default two-hour timeout close
                expiredTime: DateTime.UtcNow.AddHours(2),
                channelPayOrderNo: payOrder.ChannelOrderNo, storeId: payOrder.StoreId, storeName: payOrder.StoreName,
                agentNo: payOrder.AgentNo, isvNo: payOrder.IsvNo, extParam: request.ExtParam);

            await refundOrderRepository.AddAsync(refund, cancellationToken);
            try
            {
                await unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (System.Data.DataException)
            {
                // Base class of DbUpdateException; concurrency window covered by unique indexes: UniMchNoMchRefundNo / UQ_RefundOrder_InFlight (ADR-0007 decision 3)
                if (await refundOrderRepository.IsExistByMchRefundNoAsync(request.MchNo, request.MchRefundNo, cancellationToken))
                    throw new InvalidOperationException($"Merchant refund order number [{request.MchRefundNo}] already exists");
                if (await refundOrderRepository.HasRefundingOrderAsync(payOrder.PayOrderId, cancellationToken))
                    throw new InvalidOperationException("The pay order has an in-flight refund request, please retry later");
                throw;
            }

            return new CreateRefundOrderResult(refund.RefundOrderId, refund.State);
        }

        private async Task<PayOrder?> FindPayOrderAsync(CreateRefundOrderCommand request, CancellationToken cancellationToken)
        {
            if (!string.IsNullOrWhiteSpace(request.PayOrderId))
            {
                var order = await payOrderRepository.GetByIdAsync(request.PayOrderId, cancellationToken);
                return order != null && order.MchNo == request.MchNo ? order : null;
            }

            return await payOrderRepository.GetByMchOrderNoAsync(request.MchNo, request.MchOrderNo!, cancellationToken);
        }
    }
}