using Zentin.Payment.Application.Params;

namespace Zentin.Payment.Application.AliPay
{
    /// <summary>
    /// Alipay special merchant (ISV sub-merchant) params definition
    /// </summary>
    public class AliPayIsvSubMchParams : IsvSubMchParams
    {
        public string AppAuthToken { get; set; }
    }
}
