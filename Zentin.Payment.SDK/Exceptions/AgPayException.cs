namespace Zentin.Payment.SDK.Exceptions
{
    /// <summary>
    /// Abstract base class for AgPay exceptions 
    /// </summary>
    public abstract class AgPayException : Exception
    {
        public int StatusCode { get; private set; }

        /// <summary>
        /// Initializes a new instance
        /// </summary>
        /// <param name="errorMessage">Error message</param>
        public AgPayException(string errorMessage)
            : base(errorMessage)
        {
        }

        public AgPayException(string message, Exception innerException)
            : base(message, innerException)
        {

        }

        public AgPayException(int statusCode, string message, Exception innerException)
            : base(message, innerException)
        {
            this.StatusCode = statusCode;
        }
    }
}
