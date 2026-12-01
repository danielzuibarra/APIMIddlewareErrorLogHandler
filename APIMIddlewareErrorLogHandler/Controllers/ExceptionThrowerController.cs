using APIMIddlewareErrorLogHandler.Helpers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APIMIddlewareErrorLogHandler.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class ExceptionThrowerController : ControllerBase
    {
        /// <summary>
        /// Automatic response 401 Not Found, but can be caught by the middleware and logged in the database.
        /// </summary>
        /// <returns>Responses 401 Bad Request</returns>
        /// <exception cref="UnauthorizedAccessException"></exception>
        [HttpPost]
        [Route("UnauthorizedAccessException")]
        public async Task<IActionResult> UnauthorizedAccessException()
        {
            throw new UnauthorizedAccessException("UnauthorizedAccessException");
        }

        /// <summary>
        /// Automatic response 400 Not Found, but can be caught by the middleware and logged in the database.
        /// </summary>
        /// <remarks>This Exception is for handled exceptions by the API.</remarks>
        /// <returns>Responses 400 Bad Request</returns>
        /// <exception cref="HANDLEDException"></exception>
        [HttpDelete]
        [Route("HANDLEDException")]
        public async Task<IActionResult> HANDLEDException()
        {
            throw new HANDLEDException("HANDLEDException");
        }

        /// <summary>
        /// Automatic response 404 Not Found, but can be caught by the middleware and logged in the database.
        /// </summary>
        /// <returns>Responses 404 Not Found</returns>
        /// <exception cref="FileNotFoundException"></exception>
        [HttpGet]
        [Route("FileNotFoundException")]
        public async Task<IActionResult> FileNotFoundException()
        {
            throw new FileNotFoundException("FileNotFoundException");
        }

        /// <summary>
        /// Automatic response 500 Internal Server Error, but can be caught by the middleware and logged in the database.
        /// </summary>
        /// <returns>Responses 500 Internal Server Error</returns>
        /// <remarks>This is for any kind of exception not specified in the error handle middleware.</remarks>
        /// <exception cref="Exception"></exception>
        [HttpGet]
        [Route("GenericException")]
        public async Task<IActionResult> GenericException()
        {
            throw new Exception("GenericException");
        }
    }
}
