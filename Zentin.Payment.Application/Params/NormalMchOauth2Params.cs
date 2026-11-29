namespace Zentin.Payment.Application
{
    /// <summary>
    /// Abstract class: normal merchant params definition
    /// </summary>
    public abstract class NormalMchOauth2Params
    {
        public static NormalMchOauth2Params Factory(string ifCode, string paramsStr)
        {
            return ParamsHelper.GetParams<NormalMchOauth2Params>(ifCode, paramsStr);
        }

        /// <summary>
        /// Mask sensitive data
        /// </summary>
        /// <returns></returns>
        public abstract string DeSenData();
    }
}
