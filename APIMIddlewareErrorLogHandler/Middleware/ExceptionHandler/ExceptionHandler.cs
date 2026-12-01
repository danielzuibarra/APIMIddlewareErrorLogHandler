using APIMIddlewareErrorLogHandler.Helpers;
using APIMIddlewareErrorLogHandler.Services.ErrorHandler;
using System.Net;

namespace APIMIddlewareErrorLogHandler.Middleware.ExceptionHandler
{
    public class ExceptionHandler
    {
        private readonly RequestDelegate _next;

        public ExceptionHandler(RequestDelegate next)
        {
            _next = next;
        }
        public async Task Invoke(HttpContext context, IErrorHandlerService errorHandlerService)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                var idError = await errorHandlerService.InsertServerErrorHandler(ex);
                var response = context.Response;

                switch (ex)
                {
                    case UnauthorizedAccessException:
                        response.StatusCode = (int)HttpStatusCode.Unauthorized;
                        break;
                    case HANDLEDException
                    or ArgumentException
                    or InvalidOperationException
                    or BadHttpRequestException:
                        response.StatusCode = (int)HttpStatusCode.BadRequest;
                        break;
                    case KeyNotFoundException
                         or FileNotFoundException:
                        response.StatusCode = (int)HttpStatusCode.NotFound;
                        break;
                    default:
                        response.StatusCode = (int)HttpStatusCode.InternalServerError;
                        break;
                }
                response.ContentType = "text/plain; charset=utf-8";
                await response.WriteAsync($"{ex?.GetBaseException().Message ?? ex?.Message!} - {idError}");
            }
        }
    }
}
