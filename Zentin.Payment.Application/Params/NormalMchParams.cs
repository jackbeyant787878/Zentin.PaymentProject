namespace Zentin.Payment.Application
{
    /// <summary>
    /// Abstract class: normal merchant params definition
    /// </summary>
    public abstract class NormalMchParams
    {
        public static NormalMchParams Factory(string ifCode, string paramsStr)
        {
            return ParamsHelper.GetParams<NormalMchParams>(ifCode, paramsStr);
        }

        /// <summary>
        /// Mask sensitive data
        /// </summary>
        /// <returns></returns>
        public abstract string DeSenData();
    }
}
