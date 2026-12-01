using Zentin.Payment.Application.Dto;
using Zentin.Payment.Domain.Entities.Pay;

namespace Zentin.Payment.Application.Mapping
{
    public static class TransferOrderMappingExtensions
    {
        public static TransferOrderDto ToDto(this TransferOrder order) => new()
        {
            TransferId = order.TransferId,
            MchNo = order.MchNo,
            MchName = order.MchName,
            MchShortName = order.MchShortName!,
            AgentNo = order.AgentNo!,
            AgentName = order.AgentName!,
            AgentShortName = order.AgentShortName!,
            IsvNo = order.IsvNo!,
            IsvName = order.IsvName!,
            IsvShortName = order.IsvShortName!,
            AppId = order.AppId,
            MchType = (byte)order.MchType,
            MchOrderNo = order.MchOrderNo,
            IfCode = order.IfCode,
            EntryType = order.EntryType,
            Amount = order.Amount,
            Currency = order.Currency,
            AccountNo = order.AccountNo,
            AccountName = order.AccountName!,
            BankName = order.BankName!,
            TransferDesc = order.TransferDesc,
            ClientIp = order.ClientIp!,
            State = (byte)order.State,
            ChannelExtra = order.ChannelExtra!,
            ChannelOrderNo = order.ChannelOrderNo!,
            ErrCode = order.ErrCode!,
            ErrMsg = order.ErrMsg!,
            ExtParam = order.ExtParam!,
            NotifyUrl = order.NotifyUrl,
            SuccessTime = order.SuccessTime,
            CreatedAt = order.CreatedOnUtc,
            UpdatedAt = order.UpdatedOnUtc
        };
    }
}