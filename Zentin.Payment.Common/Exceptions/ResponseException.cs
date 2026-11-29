using System.Net;
using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;

namespace Zentin.Payment.Common.Exceptions
{
    public class ResponseException : Exception
    {
        public ActionResult ResponseEntity { get; private set; }
        /// <summary>
        /// Custom business exception
        /// </summary>
        public ResponseException(ActionResult resp)
            : base()
        {
            ResponseEntity = resp;
        }

        /// <summary>
        /// Build a text response
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static ResponseException BuildText(string text, int statusCode = (int)HttpStatusCode.OK)
        {
            var entity = new ContentResult
            {
                StatusCode = statusCode,
                Content = text,
                ContentType = MediaTypeNames.Text.Html
            };
            return new ResponseException(entity);
        }
    }
}
