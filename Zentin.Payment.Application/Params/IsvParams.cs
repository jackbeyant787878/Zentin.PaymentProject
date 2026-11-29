namespace Zentin.Payment.Application
{
    /// <summary>
    /// Abstract class: ISV params definition
    /// </summary>
    public abstract class IsvParams
    {
        public static IsvParams Factory(string ifCode, string paramsStr)
        {
            //return ParamsHelper.GetParams<IsvParams>(ifCode, paramsStr);
            return paramsStr.GetParams<IsvParams>(ifCode);
        }

        /// <summary>
        /// Mask sensitive data
        /// </summary>
        /// <returns></returns>
        public abstract string DeSenData();
    }
}
