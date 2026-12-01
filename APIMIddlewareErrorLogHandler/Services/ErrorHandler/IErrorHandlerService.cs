using APIMIddlewareErrorLogHandler.DTOs;

namespace APIMIddlewareErrorLogHandler.Services.ErrorHandler
{
    public interface IErrorHandlerService
    {
        public Task<int> InsertServerErrorHandler(Exception exception);
        public Task<ResultDTO> GetErrorsHandlers(GetErrorsHandlerDTO getErrorsHandlers, int page, int rowsPerPage);
        public Task InsertServerLog();
        public Task<int> ErrorsHandlerSeed();
    }
}
