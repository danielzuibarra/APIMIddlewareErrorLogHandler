using APIMIddlewareErrorLogHandler.DTOs;
using System.IdentityModel.Tokens.Jwt;

namespace APIMIddlewareErrorLogHandler.Middleware.TokenRequest
{
    public class TokenRequestHandler
    {
        private readonly RequestDelegate _next;

        public TokenRequestHandler(RequestDelegate next) => _next = next;

        public async Task Invoke(HttpContext context, TokenScopeDTO tokenScopeDto)
        {
            try
            {
                var requestStream = new MemoryStream();
                await context.Request.Body.CopyToAsync(requestStream);

                requestStream.Seek(0, SeekOrigin.Begin);
                context.Request.Body = requestStream;

                var token = context.Request.Headers.ContainsKey("Authorization") ?
                    context.Request.Headers["Authorization"].ToString() : null;

                if (token != null && token.StartsWith("Bearer"))
                {
                    string jwtToken = token.Substring(7);
                    var jwtSecurityToken = new JwtSecurityTokenHandler().ReadJwtToken(jwtToken);
                    var name = jwtSecurityToken.Claims.FirstOrDefault(c => c.Type == "name")?.Value;
                    var userId = jwtSecurityToken.Claims.FirstOrDefault(c => c.Type == "userid")?.Value;

                    tokenScopeDto.UserId = userId;
                    tokenScopeDto.Name = name;
                }

                await _next(context);
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
