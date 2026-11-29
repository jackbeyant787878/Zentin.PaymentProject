using System.ComponentModel;
using System.Reflection;

namespace Zentin.Payment.Common.Enumerator
{
    public static class EnumExtensions
    {
        public static string GetDescription(this Enum value)
        {
            return value.GetDescriptionOrDefault();
        }

        public static string GetDescriptionOrDefault(this Enum value, string defaultValue = null)
        {
            if (value is null)
            {
                return defaultValue;
            }
            var field = value.GetType().GetField(value.ToString());
            var attribute = field.GetCustomAttribute<DescriptionAttribute>();
            return attribute != null ? attribute.Description : value.ToString();
        }

        public static TEnum? ToEnum<TEnum>(this int value) where TEnum : struct, Enum
        {
            //return (TEnum)Enum.ToObject(typeof(TEnum), value);
            try
            {
                Type enumUnderlyingType = Enum.GetUnderlyingType(typeof(TEnum));
                if (enumUnderlyingType == typeof(byte))
                {
                    if (Enum.IsDefined(typeof(TEnum), value))
                    {
                        return (TEnum)(object)value;
                    }
                }
                else if (enumUnderlyingType == typeof(int))
                {
                    int intValue = value;
                    if (Enum.IsDefined(typeof(TEnum), intValue))
                    {
                        return (TEnum)(object)intValue;
                    }
                }
            }
            catch (Exception)
            {
            }

            return null;
        }

        public static TEnum? ToEnum<TEnum>(this byte value) where TEnum : struct, Enum
        {
            //return (TEnum)Enum.ToObject(typeof(TEnum), value);
            try
            {
                Type enumUnderlyingType = Enum.GetUnderlyingType(typeof(TEnum));
                if (enumUnderlyingType == typeof(byte))
                {
                    if (Enum.IsDefined(typeof(TEnum), value))
                    {
                        return (TEnum)(object)value;
                    }
                }
                else if (enumUnderlyingType == typeof(int))
                {
                    int intValue = value;
                    if (Enum.IsDefined(typeof(TEnum), intValue))
                    {
                        return (TEnum)(object)intValue;
                    }
                }
            }
            catch (Exception)
            {
            }

            return null;
        }

        public static TEnum? ToEnum<TEnum>(this string value) where TEnum : struct, Enum
        {
            //return (TEnum)Enum.Parse(typeof(TEnum), value);
            try
            {
                if (Enum.TryParse(typeof(TEnum), value, out object result))
                {
                    return (TEnum)result;
                }
            }
            catch (Exception)
            {
            }
            return null;
        }

        public static TEnum? ToEnum<TEnum>(this string value, bool ignoreCase) where TEnum : struct, Enum
        {
            //return (TEnum)Enum.Parse(typeof(TEnum), value, ignoreCase);
            try
            {
                if (Enum.TryParse(typeof(TEnum), value, ignoreCase, out object result))
                {
                    return (TEnum)result;
                }
            }
            catch (Exception)
            {
            }
            return null;
        }
    }

    /// <summary>
    /// Merchant type
    /// </summary>
    public enum MchInfoType
    {
        /// <summary>
        /// Merchant type: 1-normal merchant
        /// </summary>
        [Description("Normal merchant")]
        TYPE_NORMAL = 1,
        /// <summary>
        /// Merchant type: 2-ISV sub-merchant
        /// </summary>
        [Description("ISV sub-merchant")]
        TYPE_ISVSUB = 2,
    }

    /// <summary>
    /// Payment type: WECHAT-WeChat, ALIPAY-Alipay, YSFPAY-QuickPass, UNIONPAY-UnionPay, DCEPPAY-e-CNY, OTHER-Other
    /// </summary>
    public enum PayWayType
    {
        /// <summary>
        /// Payment type: WECHAT-WeChat
        /// </summary>
        [Description("WeChat")]
        WECHAT,
        /// <summary>
        /// Payment type: ALIPAY-Alipay
        /// </summary>
        [Description("Alipay")]
        ALIPAY,
        /// <summary>
        /// Payment type: YSFPAY-Alipay
        /// </summary>
        [Description("QuickPass")]
        YSFPAY,
        /// <summary>
        /// Payment type: UNIONPAY-UnionPay
        /// </summary>
        [Description("UnionPay")]
        UNIONPAY,
        /// <summary>
        /// Payment type: DCEPPAY-e-CNY
        /// </summary>
        [Description("e-CNY")]
        DCEPPAY,
        /// <summary>
        /// Payment type: OTHER-Other
        /// </summary>
        [Description("Other")]
        OTHER,
    }

    /// <summary>
    /// Order types: 1-payment, 2-refund, 3-transfer
    /// </summary>
    public enum MchNotifyRecordType
    {
        /// <summary>
        /// Payment
        /// </summary>
        [Description("Payment")]
        TYPE_PAY_ORDER = 1,
        /// <summary>
        /// Refund
        /// </summary>
        [Description("Refund")]
        TYPE_REFUND_ORDER = 2,
        /// <summary>
        /// Transfer
        /// </summary>
        [Description("Transfer")]
        TYPE_TRANSFER_ORDER = 3,
    }

    /// <summary>
    /// Notification state: 1-notifying, 2-notification succeeded, 3-notification failed
    /// </summary>
    public enum MchNotifyRecordState
    {
        /// <summary>
        /// Notifying
        /// </summary>
        [Description("Notifying")]
        STATE_ING = 1,
        /// <summary>
        /// Notification succeeded
        /// </summary>
        [Description("Notification succeeded")]
        STATE_SUCCESS = 2,
        /// <summary>
        /// Notification failed
        /// </summary>
        [Description("Notification failed")]
        STATE_FAIL = 3,
    }

    /// <summary>
    /// Payment state: 0-order created, 1-paying, 2-payment succeeded, 3-payment failed, 4-canceled, 5-refunded, 6-order closed
    /// </summary>
    public enum PayOrderState
    {
        /// <summary>
        /// Order created
        /// </summary>
        [Description("Order created")]
        STATE_INIT = 0,
        /// <summary>
        /// Paying
        /// </summary>
        [Description("Paying")]
        STATE_ING = 1,
        /// <summary>
        /// Payment succeeded
        /// </summary>
        [Description("Payment succeeded")]
        STATE_SUCCESS = 2,
        /// <summary>
        /// Payment failed
        /// </summary>
        [Description("Payment failed")]
        STATE_FAIL = 3,
        /// <summary>
        /// Canceled
        /// </summary>
        [Description("Canceled")]
        STATE_CANCEL = 4,
        /// <summary>
        /// Refunded
        /// </summary>
        [Description("Refunded")]
        STATE_REFUND = 5,
        /// <summary>
        /// Order closed
        /// </summary>
        [Description("Order closed")]
        STATE_CLOSED = 6,
    }

    public enum PayOrderRefund
    {
        /// <summary>
        /// No actual refund has occurred
        /// </summary>
        [Description("Not refunded")]
        REFUND_STATE_NONE = 0,
        /// <summary>
        /// Partially refunded
        /// </summary>
        [Description("Partially refunded")]
        REFUND_STATE_SUB = 1,
        /// <summary>
        /// Fully refunded
        /// </summary>
        [Description("Fully refunded")]
        REFUND_STATE_ALL = 2,
    }

    public enum PayOrderDivisionMode
    {
        /// <summary>
        /// This order does not allow profit sharing
        /// </summary>
        [Description("Profit sharing forbidden")]
        DIVISION_MODE_FORBID = 0,
        /// <summary>
        /// Automatically complete profit sharing per configuration after payment succeeds
        /// </summary>
        [Description("Automatic profit sharing")]
        DIVISION_MODE_AUTO = 1,
        /// <summary>
        /// Merchant manual profit sharing (unfreeze merchant amount)
        /// </summary>
        [Description("Manual profit sharing")]
        DIVISION_MODE_MANUAL = 2,
    }

    public enum PayOrderDivisionState
    {
        /// <summary>
        /// No profit sharing has occurred
        /// </summary>
        [Description("Not shared")]
        DIVISION_STATE_UNHAPPEN = 0,
        /// <summary>
        /// Waiting for profit sharing task processing
        /// </summary>
        [Description("Waiting for profit sharing")]
        DIVISION_STATE_WAIT_TASK = 1,
        /// <summary>
        /// Profit sharing in progress
        /// </summary>
        [Description("Sharing in progress")]
        DIVISION_STATE_ING = 2,
        /// <summary>
        /// Profit sharing task finished (state not reflected)
        /// </summary>
        [Description("Shared")]
        DIVISION_STATE_FINISH = 3,
    }

    public enum PayOrderDivisionRecordState
    {
        /// <summary>
        /// Pending profit sharing
        /// </summary>
        [Description("Pending profit sharing")]
        STATE_WAIT = 0,
        /// <summary>
        /// Profit sharing succeeded (explicit success)
        /// </summary>
        [Description("Profit sharing succeeded")]
        STATE_SUCCESS = 1,
        /// <summary>
        /// Profit sharing failed (explicit failure)
        /// </summary>
        [Description("Profit sharing failed")]
        STATE_FAIL = 2,
        /// <summary>
        /// Profit sharing accepted (accepted by upstream)
        /// </summary>
        [Description("Profit sharing accepted")]
        STATE_ACCEPT = 3,
    }

    /// <summary>
    /// Refund state: 0-order created, 1-refunding, 2-refund succeeded, 3-refund failed
    /// </summary>
    public enum RefundOrderState
    {
        /// <summary>
        /// Order created
        /// </summary>
        [Description("Order created")]
        STATE_INIT = 0,
        /// <summary>
        /// Refunding
        /// </summary>
        [Description("Refunding")]
        STATE_ING = 1,
        /// <summary>
        /// Refund succeeded
        /// </summary>
        [Description("Refund succeeded")]
        STATE_SUCCESS = 2,
        /// <summary>
        /// Refund failed
        /// </summary>
        [Description("Refund failed")]
        STATE_FAIL = 3,
        /// <summary>
        /// Refund task closed
        /// </summary>
        [Description("Refund closed")]
        STATE_CLOSED = 4,
    }

    /// <summary>
    /// Entry method
    /// </summary>
    public enum TransferOrderEntry
    {
        WX_CASH,
        ALIPAY_CASH,
        BANK_CARD,
    }

    /// <summary>
    /// Transfer state: 0-order created, 1-transferring, 2-transfer succeeded, 3-transfer failed, 4-order closed
    /// </summary>
    public enum TransferOrderState
    {
        /// <summary>
        /// Order created
        /// </summary>
        [Description("Order created")]
        STATE_INIT = 0,
        /// <summary>
        /// Transferring
        /// </summary>
        [Description("Transferring")]
        STATE_ING = 1,
        /// <summary>
        /// Transfer succeeded
        /// </summary>
        [Description("Transfer succeeded")]
        STATE_SUCCESS = 2,
        /// <summary>
        /// Transfer failed
        /// </summary>
        [Description("Transfer failed")]
        STATE_FAIL = 3,
        /// <summary>
        /// Transfer closed
        /// </summary>
        [Description("Transfer closed")]
        STATE_CLOSED = 4,
    }

    /// <summary>
    /// Business types: 1-order commission calculation, 2-refund offset, 3-commission withdrawal, 4-manual account adjustment
    /// </summary>
    public enum AccountBillBizType
    {
        /// <summary>
        /// Order commission calculation
        /// </summary>
        [Description("Order commission calculation")]
        ORDER_PROFIT_CALCULATE = 1,
        /// <summary>
        /// Refund offset
        /// </summary>
        [Description("Refund offset")]
        REFUND_OFFSET = 2,
        /// <summary>
        /// Commission withdrawal
        /// </summary>
        [Description("Commission withdrawal")]
        PROFIT_CASHOUT = 3,
        /// <summary>
        /// Manual account adjustment
        /// </summary>
        [Description("Manual account adjustment")]
        MANUAL_ACCOUNT_ADJUSTMENT = 4,
    }

    /// <summary>
    /// Account types: 1-wallet account, 2-in-transit account
    /// </summary>
    public enum AccountBillAccountType
    {
        /// <summary>
        /// Wallet account
        /// </summary>
        [Description("Wallet account")]
        WALLET_ACCOUNT = 1,
        /// <summary>
        /// In-transit account
        /// </summary>
        [Description("In-transit account")]
        IN_TRANSIT_ACCOUNT = 2,
    }

    /// <summary>
    /// Related order types: 1-pay order, 2-refund order, 3-withdrawal request order
    /// </summary>
    public enum AccountBillRelaBizOrderType
    {
        /// <summary>
        /// Pay order
        /// </summary>
        [Description("Pay order")]
        PAY_ORDER = 1,
        /// <summary>
        /// Refund order
        /// </summary>
        [Description("Refund order")]
        REFUND_ORDER = 2,
        /// <summary>
        /// Withdrawal request order
        /// </summary>
        [Description("Withdrawal request order")]
        CASHOUT_ORDER = 3,
    }

    /// <summary>
    /// Article type
    /// </summary>
    public enum ArticleType
    {
        /// <summary>
        /// Article type: 1-announcement
        /// </summary>
        [Description("Announcement")]
        NOTICE = 1,
    }
}
