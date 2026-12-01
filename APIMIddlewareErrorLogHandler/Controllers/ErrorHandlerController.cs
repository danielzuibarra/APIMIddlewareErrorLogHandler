using APIMIddlewareErrorLogHandler.DTOs;
using APIMIddlewareErrorLogHandler.Services.ErrorHandler;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace APIMIddlewareErrorLogHandler.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ErrorHandlerController : ControllerBase
    {
        private readonly IErrorHandlerService _errorHandlerService;

        public ErrorHandlerController(IErrorHandlerService errorHandlerService)
        {
            _errorHandlerService = errorHandlerService;
        }

        [HttpGet]
        [Route("ErrorsHandlers")]
        public async Task<IActionResult> GetErrorsHandlers([FromQuery] GetErrorsHandlerDTO getErrorsHandler, [FromHeader] int? page = 1, [FromHeader] int? rowsPerPage = 10)
        {
            var errorsHandlers = await _errorHandlerService.GetErrorsHandlers(getErrorsHandler, page == null ? 1 : (int)page, rowsPerPage == null ? 10 : (int)rowsPerPage);
            return Ok(errorsHandlers);
        }

        [HttpPost]
        [Route("ErrorsHandlerSeed")]
        public async Task<IActionResult> InsertServerLog()
        {
            await _errorHandlerService.ErrorsHandlerSeed();
            return Ok();
        }

    }
}
