namespace Zentin.Payment.Application.Params
{
    /// <summary>
    /// Abstract class: special merchant (ISV sub-merchant) params definition
    /// </summary>
    public abstract class IsvSubMchParams
    {
        public static IsvSubMchParams Factory(string ifCode, string paramsStr)
        {
            return ParamsHelper.GetParams<IsvSubMchParams>(ifCode, paramsStr);
        }
    }
}
