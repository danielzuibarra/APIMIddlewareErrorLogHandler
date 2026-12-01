

using APIMIddlewareErrorLogHandler.Enums;
using Microsoft.AspNetCore.Mvc;

namespace APIMIddlewareErrorLogHandler.DTOs
{
    public class GetErrorsHandlerDTO
    {
        private DateTime _StartDate = new DateTime(1900, 1, 1);
        private DateTime _EndDate = (DateTime.Now).AddDays(1);
        public DateTime? StartDate
        {
            get { return _StartDate; }
            set { _StartDate = value ?? _StartDate; }
        }
        public DateTime? EndDate
        {
            get { return _EndDate; }
            set { _EndDate = value ?? _EndDate; }
        }
        public LogType? LogType { get; set; }
        public int? IdErrorHandler { get; set; }
    }
}
