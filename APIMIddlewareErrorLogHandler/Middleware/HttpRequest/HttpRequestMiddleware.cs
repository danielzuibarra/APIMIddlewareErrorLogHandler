namespace APIMIddlewareErrorLogHandler.Middleware.HttpRequest
{
    public static class HttpRequestMiddleware
    {
        public static IApplicationBuilder UseHttpMiddleware(this IApplicationBuilder builder)
        {
            builder.UseMiddleware<HttpRequestHandler>();
            return builder;
        }
    }
}
