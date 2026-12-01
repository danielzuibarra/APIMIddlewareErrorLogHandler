using Microsoft.EntityFrameworkCore;

namespace APIMIddlewareErrorLogHandler.Models
{
    public class ErrorsHandlerDB : DbContext
    {
        public ErrorsHandlerDB(DbContextOptions options) : base(options) { }
        public DbSet<ErrorsHandler> ErrorsHandler { get; set; } = null!;
        public DbSet<User> User { get; set; } = null!;
    }
}
