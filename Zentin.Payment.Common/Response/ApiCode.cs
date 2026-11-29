namespace Zentin.Payment.Common.Response
{
    public class ApiCode
    {
        /// <summary>
        /// SUCCESS
        /// </summary>
        public static ApiCode SUCCESS => Init(0, "SUCCESS");// request succeeded
        /// <summary>
        /// Custom business exception
        /// </summary>
        public static ApiCode CUSTOM_FAIL => Init(9999, "Custom business exception");//Custom business exception

        /// <summary>
        /// System error {0}
        /// </summary>
        public static ApiCode SYSTEM_ERROR => Init(10, "System error {0}");
        /// <summary>
        /// Invalid parameter {0}
        /// </summary>
        public static ApiCode PARAMS_ERROR => Init(11, "Invalid parameter {0}");
        /// <summary>
        /// Database service error
        /// </summary>
        public static ApiCode DB_ERROR => Init(12, "Database service error");

        /// <summary>
        /// Create failed
        /// </summary>
        public static ApiCode SYS_OPERATION_FAIL_CREATE => Init(5000, "Create failed");
        /// <summary>
        /// Delete failed
        /// </summary>
        public static ApiCode SYS_OPERATION_FAIL_DELETE => Init(5001, "Delete failed");
        /// <summary>
        /// Update failed
        /// </summary>
        public static ApiCode SYS_OPERATION_FAIL_UPDATE => Init(5002, "Update failed");
        /// <summary>
        /// Record does not exist
        /// </summary>
        public static ApiCode SYS_OPERATION_FAIL_SELETE => Init(5003, "Record does not exist");
        /// <summary>
        /// Permission error; the current user cannot perform this operation
        /// </summary>
        public static ApiCode SYS_PERMISSION_ERROR => Init(5004, "Permission error; the current user cannot perform this operation");

        private readonly int code;

        private readonly string msg;

        public ApiCode(int code, string msg)
        {
            this.code = code;
            this.msg = msg;
        }

        private static ApiCode Init(int code, string msg) => new ApiCode(code, msg);

        public int GetCode()
        {
            return this.code;
        }

        public string GetMsg()
        {
            return this.msg;
        }
    }
}
