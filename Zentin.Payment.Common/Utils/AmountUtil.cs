namespace Zentin.Payment.Common.Utils
{
    public class AmountUtil
    {
        /// <summary>
        /// Calculate percentage-based fees (order amount * actual rate; result rounded half up to 0 decimal places)
        /// </summary>
        /// <param name="amount">order amount (same format as in the database; in cents)</param>
        /// <param name="rate">rate (same format as in the database; the actual rate value, e.g. pass 0.0055 for a 0.55% rate)</param>
        /// <returns></returns>
        public static long CalPercentageFee(long amount, decimal rate) => CalPercentageFee(amount, rate, MidpointRounding.AwayFromZero);

        /// <summary>
        /// Calculate percentage-based fees (order amount * actual rate; result rounded half up/floored/ceiled to 0 decimal places)
        /// </summary>
        /// <param name="amount">order amount (same format as in the database; in cents)</param>
        /// <param name="rate">rate (same format as in the database; the actual rate value, e.g. pass 0.0055 for a 0.55% rate)</param>
        /// <param name="mode">mode, see: MidpointRounding.AwayFromZero (round half up)   MidpointRounding.ToNegativeInfinity (floor)   MidpointRounding.ToPositiveInfinity (ceiling)</param>
        /// <returns></returns>
        public static long CalPercentageFee(long amount, decimal rate, MidpointRounding mode) => (long)Decimal.Round(amount * rate, 0, mode);

        /// <summary>
        /// Calculate percentage-based fees (refund amount / payment amount * acquiring fee; result rounded half up to 0 decimal places)
        /// </summary>
        /// <param name="refundAmount">refund amount (same format as in the database; in cents)</param>
        /// <param name="payAmount">payment amount (same format as in the database; in cents)</param>
        /// <param name="mchOrderFeeAmount">acquiring fee (same format as in the database; in cents)</param>
        /// <returns></returns>
        public static long CalPercentageFee(long refundAmount, long payAmount, long mchOrderFeeAmount) => CalPercentageFee(refundAmount, payAmount, mchOrderFeeAmount, MidpointRounding.AwayFromZero);

        /// <summary>
        /// Calculate percentage-based fees (refund amount / payment amount * acquiring fee; result rounded half up/floored/ceiled to 0 decimal places)
        /// </summary>
        /// <param name="refundAmount">refund amount (same format as in the database; in cents)</param>
        /// <param name="payAmount">payment amount (same format as in the database; in cents)</param>
        /// <param name="mchOrderFeeAmount">acquiring fee (same format as in the database; in cents)</param>
        /// <param name="mode">mode, see: MidpointRounding.AwayFromZero (round half up)   MidpointRounding.ToNegativeInfinity (floor)   MidpointRounding.ToPositiveInfinity (ceiling)</param>
        /// <returns></returns>
        public static long CalPercentageFee(long refundAmount, long payAmount, long mchOrderFeeAmount, MidpointRounding mode) => (long)Decimal.Round(refundAmount / (decimal)payAmount * mchOrderFeeAmount, 0, mode);

        /// <summary>
        /// Convert a long amount in cents to yuan (long format), e.g. 100 cents becomes 1.00 yuan.
        /// </summary>
        /// <param name="amount"></param>
        /// <returns></returns>
        public static string ConvertCent2Dollar(string amount) => ConvertCent2Dollar(Convert.ToInt64(amount));

        /// <summary>
        /// Convert a long amount in cents to yuan (long format), e.g. 100 cents becomes 1.00 yuan.
        /// </summary>
        /// <param name="amount">the amount</param>
        /// <returns></returns>
        public static string ConvertCent2Dollar(long amount) => (Convert.ToDecimal(amount) / 100M).ToString("0.00");

        /// <summary>
        /// Convert a long amount in cents to yuan (long format), e.g. 100 cents becomes 1.00 yuan.
        /// </summary>
        /// <param name="amount">the amount</param>
        /// <returns></returns>
        public static string ConvertCent2Dollar(long amount, int decimals, MidpointRounding mode) => Decimal.Round((Convert.ToDecimal(amount) / 100M), decimals, mode).ToString("0.00");

        /// <summary>
        /// Convert an amount in yuan to cents, e.g. 1.00 yuan becomes 100 cents.
        /// </summary>
        /// <param name="amount">the amount</param>
        /// <returns></returns>
        public static long ConvertDollar2Cent(string amount) => ConvertDollar2Cent(Convert.ToDecimal(amount));

        /// <summary>
        /// Convert an amount in yuan to cents, e.g. 1.00 yuan becomes 100 cents.
        /// </summary>
        /// <param name="amount">the amount</param>
        /// <returns></returns>
        public static long ConvertDollar2Cent(decimal amount) => Convert.ToInt64(amount * 100M);
    }
}
