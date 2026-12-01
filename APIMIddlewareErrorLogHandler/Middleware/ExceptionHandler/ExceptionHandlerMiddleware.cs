namespace APIMIddlewareErrorLogHandler.Middleware.ExceptionHandler
{
    public static class ExceptionHandlerMiddleware
    {
        public static IApplicationBuilder UseExceptionHandlerMiddleware(this IApplicationBuilder builder)
        {
            builder.UseMiddleware<ExceptionHandler>();
            return builder;
        }
    }
}
