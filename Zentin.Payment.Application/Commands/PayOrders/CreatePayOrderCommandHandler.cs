using MediatR;
using Zentin.Payment.Domain.Abstractions;
using Zentin.Payment.Domain.Entities.Order;
using Zentin.Payment.Domain.IRepositories;

namespace Zentin.Payment.Application.Commands.PayOrders
{
    public sealed class CreatePayOrderCommandHandler(
        IPayOrderRepository payOrderRepository,
        IUnitOfWork unitOfWork) : IRequestHandler<CreatePayOrderCommand, CreatePayOrderResult>
    {
        public async Task<CreatePayOrderResult> Handle(CreatePayOrderCommand request, CancellationToken cancellationToken)
        {
            // Donor AbstractPayOrderController.cs:133: merchant order number dedup; DB unique index UniMchNoMchOrderNo covers the concurrency window
            if (await payOrderRepository.IsExistByMchOrderNoAsync(request.MchNo, request.MchOrderNo, cancellationToken))
                throw new InvalidOperationException($"Merchant order number already exists: {request.MchOrderNo}");

            // Donor AmountUtil.cs:20: amount x fee rate, rounded to cents (away from zero)
            var feeAmount = (long)decimal.Round(request.Amount * request.MchFeeRate, 0, MidpointRounding.AwayFromZero);
            // Donor SeqUtil.cs:25-33: order number = "P" + snowflake ID
            var payOrderId = "P" + SnowflakeIdGenerator.GetSnowflakeId();
            // Donor AbstractPayOrderController.cs:344-352: relative seconds TTL, default two hours
            var expiredTime = request.ExpiredTime
                ?? DateTime.UtcNow.AddSeconds(request.ExpiredSeconds ?? 2 * 60 * 60);

            var order = PayOrder.Create(
                payOrderId, request.MchNo, request.MchName, request.AppId, request.MchOrderNo,
                request.WayCode, request.WayType, request.Amount, request.MchFeeRate, feeAmount,
                request.Subject, request.Body, request.NotifyUrl, expiredTime,
                currency: request.Currency ?? "CNY",
                storeId: request.StoreId, clientIp: request.ClientIp,
                extParam: request.ExtParam, returnUrl: request.ReturnUrl,
                sellerRemark: request.SellerRemark, buyerRemark: request.BuyerRemark,
                qrcId: request.QrcId, divisionMode: request.DivisionMode ?? 0);

            await payOrderRepository.AddAsync(order, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return new CreatePayOrderResult(order.PayOrderId, order.State);
        }
    }
}