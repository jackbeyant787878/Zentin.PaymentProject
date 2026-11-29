namespace Zentin.Payment.Common.Utils
{
    /// <summary>
    /// Sequence number generation utility
    /// </summary>
    public class SeqUtil
    {
        private const string PAY_ORDER_SEQ_PREFIX = "P";
        private const string REFUND_ORDER_SEQ_PREFIX = "R";
        private const string MHO_ORDER_SEQ_PREFIX = "M";
        private const string TRANSFER_ID_SEQ_PREFIX = "T";
        private const string DIVISION_BATCH_ID_SEQ_PREFIX = "D";
        private const string BILL_ID_SEQ_PREFIX = "B";

        private static bool IS_USE_MP_ID = true;
        public static void Initialize(bool useSnowflakeId)
        {
            IS_USE_MP_ID = useSnowflakeId;
        }

        /// <summary>
        /// Generate a payment order ID
        /// </summary>
        /// <returns></returns>
        public static string GenPayOrderId()
        {
            if (IS_USE_MP_ID)
            {
                return $"{PAY_ORDER_SEQ_PREFIX}{IdWorker.Instance.NextId()}";
            }
            Random rd = new Random();
            return $"{PAY_ORDER_SEQ_PREFIX}{DateTime.Now:yyyyMMddHHmmssFFF}{rd.Next(9999):d4}";
        }

        /// <summary>
        /// Generate a refund order ID
        /// </summary>
        /// <returns></returns>
        public static string GenRefundOrderId()
        {
            if (IS_USE_MP_ID)
            {
                return $"{REFUND_ORDER_SEQ_PREFIX}{IdWorker.Instance.NextId()}";
            }
            Random rd = new Random();
            return $"{REFUND_ORDER_SEQ_PREFIX}{DateTime.Now:yyyyMMddHHmmssFFF}{rd.Next(9999):d4}";
        }

        /// <summary>
        /// Simulate generating a merchant order ID
        /// </summary>
        /// <returns></returns>
        public static string GenMhoOrderId()
        {
            if (IS_USE_MP_ID)
            {
                return $"{MHO_ORDER_SEQ_PREFIX}{IdWorker.Instance.NextId()}";
            }
            Random rd = new Random();
            return $"{MHO_ORDER_SEQ_PREFIX}{DateTime.Now:yyyyMMddHHmmssFFF}{rd.Next(9999):d4}";
        }

        /// <summary>
        /// Simulate generating a transfer order ID
        /// </summary>
        /// <returns></returns>
        public static string GenTransferId()
        {
            if (IS_USE_MP_ID)
            {
                return $"{TRANSFER_ID_SEQ_PREFIX}{IdWorker.Instance.NextId()}";
            }
            Random rd = new Random();
            return $"{TRANSFER_ID_SEQ_PREFIX}{DateTime.Now:yyyyMMddHHmmssFFF}{rd.Next(9999):d4}";
        }

        /// <summary>
        /// Simulate generating a profit sharing batch ID
        /// </summary>
        /// <returns></returns>
        public static string GenDivisionBatchId()
        {
            if (IS_USE_MP_ID)
            {
                return $"{DIVISION_BATCH_ID_SEQ_PREFIX}{IdWorker.Instance.NextId()}";
            }
            Random rd = new Random();
            return $"{DIVISION_BATCH_ID_SEQ_PREFIX}{DateTime.Now:yyyyMMddHHmmssFFF}{rd.Next(9999):d4}";
        }

        /// <summary>
        /// Simulate generating a bill ID
        /// </summary>
        /// <returns></returns>
        public static string GenBillId()
        {
            if (IS_USE_MP_ID)
            {
                return $"{BILL_ID_SEQ_PREFIX}{IdWorker.Instance.NextId()}";
            }
            Random rd = new Random();
            return $"{BILL_ID_SEQ_PREFIX}{DateTime.Now:yyyyMMddHHmmssFFF}{rd.Next(9999):d4}";
        }

        /// <summary>
        /// Generate a merchant number
        /// </summary>
        /// <returns></returns>
        public static string GenMchNo()
        {
            return $"M{DateTimeOffset.Now.ToUnixTimeSeconds()}";
        }

        /// <summary>
        /// Generate an AppId
        /// </summary>
        /// <returns></returns>
        public static string GenAppId()
        {
            return Guid.NewGuid().ToString("N").Substring(0, 24);
        }

        /// <summary>
        /// Generate an agent number
        /// </summary>
        /// <returns></returns>
        public static string GenAgentNo()
        {
            return $"A{DateTimeOffset.Now.ToUnixTimeSeconds()}";
        }

        /// <summary>
        /// Generate an ISV number
        /// </summary>
        /// <returns></returns>
        public static string GenIsvNo()
        {
            return $"V{DateTimeOffset.Now.ToUnixTimeSeconds()}";
        }
    }
}
