using System.Net;

namespace Qlabs.Exceptions
{
    public class ForbiddenAccessException : ApiException
    {
        public ForbiddenAccessException(string message)
            : base(message, (int)HttpStatusCode.Forbidden)
        {
        }
    }
}
