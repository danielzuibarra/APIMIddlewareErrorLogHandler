using APIMIddlewareErrorLogHandler.Services.Authorization;
using APIMIddlewareErrorLogHandler.Services.ErrorHandler;
using Microsoft.AspNetCore.Authentication.Negotiate;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APIMIddlewareErrorLogHandler.Controllers
{
    [Route("[controller]")]
    [Authorize(AuthenticationSchemes = NegotiateDefaults.AuthenticationScheme)]
    public class AuthorizationController : Controller
    {
        private readonly Services.Authorization.IAuthorizationService _authorizationService;

        public AuthorizationController(Services.Authorization.IAuthorizationService authorizationService)
        {
            _authorizationService = authorizationService;

        }

        [HttpGet("Token")]
        public async Task<IActionResult> Token([FromHeader] int userId = 1345)
        {
            var resultado = await _authorizationService.GetToken(userId);

            if (resultado == null) { return Unauthorized(); }

            return Ok(resultado);
        }
    }
}
