using System.Net;

namespace Qlabs.Exceptions
{
    public class ValidationException : ApiException
    {
        public ValidationException(string message)
            : base(message, (int)HttpStatusCode.BadRequest)
        {
        }
    }
}
