using APIMIddlewareErrorLogHandler.DTOs;
using APIMIddlewareErrorLogHandler.Services.ErrorHandler;

namespace APIMIddlewareErrorLogHandler.Middleware.HttpRequest
{
    public class HttpRequestHandler
    {
        private readonly RequestDelegate _next;

        public HttpRequestHandler(RequestDelegate next) => _next = next;

        public async Task Invoke(HttpContext context, HttpRequestScopeDTO httpRequestScopeDTO, IErrorHandlerService errorHandlerService)
        {
            try
            {
                var requestStream = new MemoryStream();
                await context.Request.Body.CopyToAsync(requestStream);

                requestStream.Seek(0, SeekOrigin.Begin);
                context.Request.Body = requestStream;

                httpRequestScopeDTO.Url = context.Request.Path.Value;
                httpRequestScopeDTO.Method = context.Request.Method;
                httpRequestScopeDTO.Headers = context.Request.Headers;
                httpRequestScopeDTO.Query = context.Request.Query;
                httpRequestScopeDTO.Body = context.Request.Body;
                httpRequestScopeDTO.HasFormContentType = context.Request.HasFormContentType;
                if (context.Request.HasFormContentType)
                {
                    httpRequestScopeDTO.Form = context.Request.Form;
                }
                httpRequestScopeDTO.RouteValues = context.Request.RouteValues;

                await _next(context);
                await errorHandlerService.InsertServerLog();

            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
