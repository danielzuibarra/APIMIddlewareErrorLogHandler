namespace APIMIddlewareErrorLogHandler.Services.Authorization
{
    public interface IAuthorizationService
    {
        Task<string> GetToken(int userId);
    }
}
