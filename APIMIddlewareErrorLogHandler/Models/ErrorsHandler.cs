using System.ComponentModel.DataAnnotations;

namespace APIMIddlewareErrorLogHandler.Models
{
    public class ErrorsHandler
    {
        [Key]
        public int IdErrorHandler { get; set; }

        public int? UserId { get; set; }

        public string? Path { get; set; }

        public DateTime ErrorDate { get; set; }

        public string? ErrorMessage { get; set; }

        public string? ErrorData { get; set; }

        public string ErrorType { get; set; } = null!;

        public string? RequestUrl { get; set; }

        public string? RequestMethod { get; set; }

        public string? Browser { get; set; }

        public string? Ip { get; set; }

        public string? Category { get; set; }
    }
}
