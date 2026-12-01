using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace APIMIddlewareErrorLogHandler.Models
{
    public class User
    {
        [Key]
        public int IdUser { get; set; }

        public string Name { get; set; } = null!;

        public bool Enable { get; set; }

        public DateTime? Edited { get; set; }

        public string? UEdited { get; set; }

        public DateTime Created { get; set; }

        public string UCreated { get; set; } = null!;
    }
}
