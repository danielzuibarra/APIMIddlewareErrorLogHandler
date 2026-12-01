using System.Globalization;

namespace APIMIddlewareErrorLogHandler.Helpers
{
    public class HANDLEDException : Exception
    {
        public HANDLEDException() : base() { }

        public HANDLEDException(string message) : base(message) { }

        public HANDLEDException(string message, params object[] args)
            : base(String.Format(CultureInfo.CurrentCulture, message, args))
        {
        }
    }
}
