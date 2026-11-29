using Zentin.Payment.Common.Utils;
using Newtonsoft.Json.Linq;

namespace Zentin.Payment.Common.Response
{
    public class ApiRes
    {
        /// <summary>
        /// Business response code
        /// </summary>
        public int Code { get; set; }

        /// <summary>
        /// Business response message
        /// </summary>
        public string Msg { get; set; }

        /// <summary>
        /// Data object
        /// </summary>
        public object Data { get; set; }

        /// <summary>
        /// Signature value
        /// </summary>
        public string Sign { get; set; }

        public ApiRes() { }

        public ApiRes(int code, string msg, object data, string sign)
        {
            this.Code = code;
            this.Msg = msg;
            this.Data = data;
            this.Sign = sign;
        }

        /// <summary>
        /// Business processing succeeded
        /// </summary>
        /// <returns></returns>
        public static ApiRes Ok()
        {
            return Ok(null);
        }

        /// <summary>
        /// Business processing succeeded
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static ApiRes Ok(object data)
        {
            return new ApiRes(ApiCode.SUCCESS.GetCode(), ApiCode.SUCCESS.GetMsg(), data, sign: null);
        }

        /// <summary>
        /// Business processing succeeded, with automatic signing
        /// </summary>
        /// <param name="data"></param>
        /// <param name="mchKey"></param>
        /// <returns></returns>
        public static ApiRes OkWithSign(object data, string signType, string mchKey)
        {
            if (data == null)
            {
                return new ApiRes(ApiCode.SUCCESS.GetCode(), ApiCode.SUCCESS.GetMsg(), data: null, sign: null);
            }
            var jsonObject = JObject.FromObject(data);
            string sign = AgPayUtil.Sign(jsonObject, signType, mchKey);
            return new ApiRes(ApiCode.SUCCESS.GetCode(), ApiCode.SUCCESS.GetMsg(), data, sign);
        }

        /// <summary>
        /// Business processing succeeded, returning a simple JSON object
        /// </summary>
        /// <param name="key"></param>
        /// <param name="val"></param>
        /// <returns></returns>
        public static ApiRes Ok4newJson(string key, object val)
        {
            return Ok(new Dictionary<string, object> { { key, val } });
        }

        /// <summary>
        /// Business processing failed
        /// </summary>
        /// <param name="apiCode"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        public static ApiRes Fail(ApiCode apiCode, params string[] args)
        {
            return Fail(apiCode, null, args);
        }

        /// <summary>
        /// Business processing failed
        /// </summary>
        /// <param name="apiCode"></param>
        /// <param name="data"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        public static ApiRes Fail(ApiCode apiCode, object data, params string[] args)
        {
            if (args == null || args.Length <= 0)
            {
                return new ApiRes(apiCode.GetCode(), apiCode.GetMsg(), null, null);
            }
            return new ApiRes(apiCode.GetCode(), string.Format(apiCode.GetMsg(), args), data, null);
        }

        /// <summary>
        /// Custom error message; returns the given error message unchanged
        /// </summary>
        /// <param name="customMsg"></param>
        /// <returns></returns>
        public static ApiRes CustomFail(string customMsg)
        {
            return new ApiRes(ApiCode.CUSTOM_FAIL.GetCode(), customMsg, null, null);
        }
        public static ApiRes CustomFail(string[] customMsgs)
        {
            return new ApiRes(ApiCode.CUSTOM_FAIL.GetCode(), string.Join(";", customMsgs), null, null);
        }
    }
}
