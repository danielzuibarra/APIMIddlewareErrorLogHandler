namespace APIMIddlewareErrorLogHandler.Middleware.TokenRequest
{
    public static class TokenRequestMiddleware
    {
        public static IApplicationBuilder UseTokenMiddleware(this IApplicationBuilder builder)
        {
            builder.UseMiddleware<TokenRequestHandler>();
            return builder;
        }
    }
}
