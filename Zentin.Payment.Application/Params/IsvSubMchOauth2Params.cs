namespace Zentin.Payment.Application.Params
{
    /// <summary>
    /// Abstract class: merchant oauth2 params definition
    /// </summary>
    public abstract class IsvSubMchOauth2Params
    {
        public static IsvSubMchOauth2Params Factory(string ifCode, string paramsStr)
        {
            return paramsStr.GetParams<IsvSubMchOauth2Params>(ifCode);
        }

        /// <summary>
        /// Mask sensitive data
        /// </summary>
        /// <returns></returns>
        public abstract string DeSenData();
    }
}
