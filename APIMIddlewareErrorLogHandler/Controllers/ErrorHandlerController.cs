using APIMIddlewareErrorLogHandler.DTOs;
using APIMIddlewareErrorLogHandler.Services.ErrorHandler;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APIMIddlewareErrorLogHandler.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class ErrorHandlerController : ControllerBase
    {
        private readonly IErrorHandlerService _errorHandlerService;

        public ErrorHandlerController(IErrorHandlerService errorHandlerService)
        {
            _errorHandlerService = errorHandlerService;
        }

        /// <summary>
        /// Retrieves a paginated collection of error handlers that match the specified filter criteria.
        /// </summary>
        /// <param name="getErrorsHandler">Filter criteria used to select error handlers.</param>
        /// <param name="page">Page number to retrieve. Uses 1 when not provided.</param>
        /// <param name="rowsPerPage">Number of items to include per page. Uses 10 when not provided.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains an <see cref="IActionResult"/>
        /// with the matching error handlers.</returns>
        [HttpGet]
        [Route("ErrorsHandlers")]
        public async Task<IActionResult> GetErrorsHandlers([FromQuery] GetErrorsHandlerDTO getErrorsHandler, [FromHeader] int? page = 1, [FromHeader] int? rowsPerPage = 10)
        {
            var errorsHandlers = await _errorHandlerService.GetErrorsHandlers(getErrorsHandler, page == null ? 1 : (int)page, rowsPerPage == null ? 10 : (int)rowsPerPage);
            return Ok(errorsHandlers);
        }

        /// <summary>
        /// Handles a POST request to the ErrorsHandlerSeedRquest route and returns a successful response.
        /// </summary>
        /// <remarks>Parameters are bound from query, body, header, and route sources, with default values
        /// applied when values are not provided.</remarks>
        /// <param name="fromQueryTest">Query string value bound from the request.</param>
        /// <param name="fromBodyTest">Request body value bound from the request content.</param>
        /// <param name="fromHeaderTest">Header value bound from the request headers.</param>
        /// <param name="fromRouteTest">Route segment value bound from the URL path.</param>
        /// <returns>A task that resolves to an IActionResult containing a 200 OK response.</returns>
        [HttpPost]
        [Route("ErrorsHandlerSeedRquest/{fromRouteTest}")]
        public async Task<IActionResult> ErrorsHandlerSeed(
                [FromQuery] string fromQueryTest = "from query value", 
                [FromBody] string fromBodyTest = "from body value",
                [FromHeader] string fromHeaderTest = "from header value",
                [FromRoute] string fromRouteTest = "941")
        {
            return Ok();
        }

    }
}
