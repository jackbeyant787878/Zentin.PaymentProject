using Newtonsoft.Json;

namespace Zentin.Payment.Application.YsePay
{
    /// <summary>
    /// Ysepay normal merchant params definition
    /// </summary>
    public class YsePayNormalMchParams : NormalMchParams
    {
        public override string DeSenData()
        {
            return JsonConvert.SerializeObject(this);
        }
    }
}
