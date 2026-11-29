namespace Zentin.Payment.Application
{
    /// <summary>
    /// Abstract class: ISV oauth2 params definition
    /// </summary>
    public abstract class IsvOauth2Params
    {
        public static IsvOauth2Params Factory(string ifCode, string paramsStr)
        {
            return paramsStr.GetParams<IsvOauth2Params>(ifCode);
        }

        /// <summary>
        /// Mask sensitive data
        /// </summary>
        /// <returns></returns>
        public abstract string DeSenData();
    }
}
