

using Zentin.Payment.Application.Contracts.Queries.Abstractions;

namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// Statistic query
    /// </summary>
    public class StatisticQueryDto : DatePagedQuery
    {
        /// <summary>
        /// Merchant number
        /// </summary>
        public string MchNo { get; set; }

        /// <summary>
        /// Merchant name
        /// </summary>
        public string MchName { get; set; }

        /// <summary>
        /// Agent number
        /// </summary>
        public string AgentNo { get; set; }

        /// <summary>
        /// Agent name
        /// </summary>
        public string AgentName { get; set; }

        /// <summary>
        /// ISV number
        /// </summary>
        public string IsvNo { get; set; }

        /// <summary>
        /// ISV name
        /// </summary>
        public string IsvName { get; set; }

        /// <summary>
        /// Channel code
        /// </summary>
        public string IfCode { get; set; }

        /// <summary>
        /// Channel name
        /// </summary>
        public string IfName { get; set; }

        /// <summary>
        /// Store ID
        /// </summary>
        public long? StoreId { get; set; }

        /// <summary>
        /// Store name
        /// </summary>
        public string StoreName { get; set; }

        /// <summary>
        /// Pay way code
        /// </summary>
        public string WayCode { get; set; }

        /// <summary>
        /// Pay way name
        /// </summary>
        public string WayName { get; set; }

        /// <summary>
        /// Pay type: WECHAT-WeChat, ALIPAY-Alipay, YSFPAY-UnionPay QuickPass, UNIONPAY-UnionPay, DCEPPAY-digital RMB, OTHER-other
        /// </summary>
        public string WayType { get; set; }

        public string QueryDateType { get; set; }

        public string Method { get; set; }

        public string Format { get; set; } = "yyyy-MM-dd";

        public override void BindDateRange()
        {
            base.BindDateRange();

            switch (QueryDateType)
            {
                case StatisticConstants.QueryDateType.DAY:
                    Format = "yyyy-MM-dd";
                    CreatedStart ??= DateTime.Today.AddMonths(-1);
                    CreatedEnd ??= DateTime.Today.AddSeconds(-1);
                    break;
                case StatisticConstants.QueryDateType.MONTH:
                    Format = "yyyy-MM";
                    CreatedStart ??= DateTime.Today.AddYears(-1);
                    CreatedEnd ??= DateTime.Today.AddSeconds(-1);
                    break;
                case StatisticConstants.QueryDateType.YEAR:
                    Format = "yyyy";
                    CreatedStart ??= DateTime.Today.AddYears(-1);
                    CreatedEnd ??= DateTime.Today.AddSeconds(-1);
                    break;
                default:
                    break;
            }
        }
    }

    public class StatisticConstants
    {
        public interface Method
        {
            public const string TRANSACTION = "transaction";
            public const string MCH = "mch";
            public const string STORE = "store";
            public const string WAY_CODE = "wayCode";
            public const string WAY_TYPE = "wayType";
            public const string AGENT = "agent";
            public const string ISV = "isv";
            public const string CHANNEL = "channel";
        }

        public interface QueryDateType
        {
            public const string DAY = "day";
            public const string MONTH = "month";
            public const string YEAR = "year";
        }
    }
}
