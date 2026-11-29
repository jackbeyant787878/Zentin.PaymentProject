namespace Zentin.Payment.Application.Params.JlPay
{
    /// <summary>
    /// Jialian special merchant (ISV sub-merchant) params definition
    /// </summary>
    public class JlPayIsvSubMchParams : IsvSubMchParams
    {
        /// <summary>
        /// Merchant number
        /// </summary>
        public string MchId { get; set; }

        /// <summary>
        /// Terminal number
        /// </summary>
        public string TermNo { get; set; }
    }
}
