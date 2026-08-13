using System.Net;

namespace Qlabs.Exceptions
{
    public class ConflictException : ApiException
    {
        public ConflictException(string message)
            : base(message, (int)HttpStatusCode.Conflict)
        {
        }
    }
}
