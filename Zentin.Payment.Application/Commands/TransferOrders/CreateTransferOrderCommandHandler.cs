using MediatR;
using Zentin.Payment.Application.Dto;
using Zentin.Payment.Application.Mapping;
using Zentin.Payment.Domain.Abstractions;
using Zentin.Payment.Domain.Entities.Pay;
using Zentin.Payment.Domain.IRepositories;

namespace Zentin.Payment.Application.Commands.TransferOrders
{
    public sealed class CreateTransferOrderCommandHandler(
        ITransferOrderRepository transferOrderRepository,
        IUnitOfWork unitOfWork) : IRequestHandler<CreateTransferOrderCommand, TransferOrderDto>
    {
        public async Task<TransferOrderDto> Handle(CreateTransferOrderCommand request, CancellationToken cancellationToken)
        {
            // Donor TransferOrderController.cs:67-71: MchOrderNo dedup
            if (await transferOrderRepository.IsExistByMchOrderNoAsync(request.MchNo, request.MchOrderNo, cancellationToken))
                throw new InvalidOperationException($"Merchant order number already exists: {request.MchOrderNo}");

            // Donor SeqUtil.cs:67-70: transferId = "T" + snowflake ID
            var transferId = "T" + SnowflakeIdGenerator.GetSnowflakeId();

            // Donor TransferOrderController.cs:181: ClientIp fallback
            var clientIp = request.ClientIp;

            var order = TransferOrder.Create(
                transferId: transferId,
                mchNo: request.MchNo,
                mchName: request.MchName,
                appId: request.AppId,
                mchOrderNo: request.MchOrderNo,
                ifCode: request.IfCode,
                entryType: request.EntryType,
                amount: request.Amount,
                accountNo: request.AccountNo,
                notifyUrl: request.NotifyUrl,
                transferDesc: request.TransferDesc,
                currency: request.Currency ?? "CNY",
                mchType: request.MchType,
                accountName: request.AccountName,
                bankName: request.BankName,
                clientIp: clientIp,
                channelExtra: request.ChannelExtra,
                extParam: request.ExtParam);

            await transferOrderRepository.AddAsync(order, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return order.ToDto();
        }
    }
}