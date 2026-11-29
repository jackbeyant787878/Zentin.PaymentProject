using Zentin.Payment.Application.Dto;
using Zentin.Payment.Domain.Entities.Order;

namespace Zentin.Payment.Application.Mapping
{
    public static class RefundOrderMappingExtensions
    {
        public static RefundOrderDto ToDto(this RefundOrder refund) => new()
        {
            RefundOrderId = refund.RefundOrderId,
            PayOrderId = refund.PayOrderId,
            ChannelPayOrderNo = refund.ChannelPayOrderNo!,
            MchNo = refund.MchNo,
            MchName = refund.MchName,
            MchShortName = refund.MchShortName!,
            AgentNo = refund.AgentNo!,
            AgentName = refund.AgentName!,
            AgentShortName = refund.AgentShortName!,
            IsvNo = refund.IsvNo!,
            IsvName = refund.IsvName!,
            IsvShortName = refund.IsvShortName!,
            AppId = refund.AppId,
            AppName = refund.AppName!,
            StoreId = refund.StoreId,
            StoreName = refund.StoreName!,
            MchType = (byte)refund.MchType,
            MchRefundNo = refund.MchRefundNo,
            WayCode = refund.WayCode,
            WayType = refund.WayType,
            IfCode = refund.IfCode,
            PayAmount = refund.PayAmount,
            RefundAmount = refund.RefundAmount,
            RefundFeeAmount = refund.RefundFeeAmount,
            Currency = refund.Currency,
            State = (byte)refund.State,
            ClientIp = refund.ClientIp!,
            RefundReason = refund.RefundReason,
            ChannelOrderNo = refund.ChannelOrderNo!,
            ErrCode = refund.ErrCode!,
            ErrMsg = refund.ErrMsg!,
            ChannelExtra = refund.ChannelExtra!,
            NotifyUrl = refund.NotifyUrl!,
            ExtParam = refund.ExtParam!,
            SuccessTime = refund.SuccessTime,
            ExpiredTime = refund.ExpiredTime ?? default,
            CreatedAt = refund.CreatedOnUtc,
            UpdatedAt = refund.UpdatedOnUtc
        };
    }
}