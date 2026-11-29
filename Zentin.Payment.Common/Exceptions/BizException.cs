
using Zentin.Payment.Common.Response;

namespace Zentin.Payment.Common.Exceptions
{
    public class BizException : Exception
    {
        public ApiRes ApiRes { get; private set; }

        /// <summary>
        /// Custom business exception
        /// </summary>
        /// <param name="errorMessage">error message</param>
        public BizException(string errorMessage)
            : base(errorMessage)
        {
            this.ApiRes = ApiRes.CustomFail(errorMessage);
        }

        public BizException(ApiCode apiCodeEnum, params string[] args)
            : base()
        {
            this.ApiRes = ApiRes.Fail(apiCodeEnum, args);
        }

        public BizException(ApiRes apiRes)
            : base(apiRes.Msg)
        {
            this.ApiRes = apiRes;
        }
    }
}
