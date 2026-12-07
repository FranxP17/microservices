using Auth.Application.Dtos.Auth;
using Auth.Application.Ports.In;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.RateLimiting;

namespace Auth.Api.Controllers
{
    [ApiController]
    [Route("api/v1/auth")]
    public class AuthController(IAuthUseCase authUseCase) : ControllerBase
    {
        private readonly IAuthUseCase _authUseCase = authUseCase;

        [HttpPost("register")]
        [EnableRateLimiting("register")]
        public async Task<IActionResult> Register([FromBody] CreateRequestDto request)
        {
            var response = await _authUseCase.ExecuteCreateAsync(request);
            return Ok(new { message = response });
        }

        [HttpPost("register/step-1")]
        [EnableRateLimiting("register")]
        public async Task<IActionResult> RegisterStep1([FromBody] RegisterStep1RequestDto request)
        {
            var response = await _authUseCase.ExecuteRegisterStep1Async(request);
            return Ok(response);
        }

        [HttpPost("register/step-2")]
        [EnableRateLimiting("register")]
        public async Task<IActionResult> RegisterStep2([FromBody] RegisterStep2RequestDto request)
        {
            var response = await _authUseCase.ExecuteRegisterStep2Async(request);
            return Ok(new { message = response });
        }

        [HttpPost("register/step-3")]
        [EnableRateLimiting("register")]
        public async Task<IActionResult> RegisterStep3([FromBody] RegisterStep3RequestDto request)
        {
            var response = await _authUseCase.ExecuteRegisterStep3Async(request);
            return Ok(new { message = response });
        }

        [HttpPost("login")]
        [EnableRateLimiting("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            var loginData = await _authUseCase.ExecuteLoginAsync(request);
            var expiresMinutesRaw = Environment.GetEnvironmentVariable("JWT_EXPIRYMINUTES");
            var expiresMinutes = int.TryParse(expiresMinutesRaw, out var value) ? value : 15;

            var expiresAt = DateTime.UtcNow.AddMinutes(expiresMinutes);

            Response.Cookies.Append("access_token", loginData.AccessToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = expiresAt
            });

            Response.Cookies.Append("refresh_token", loginData.RefreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = loginData.RefreshExpiresAt
            });

            return Ok(new
            {
                message = "Login exitoso",
                role = loginData.Role
            });
        }

        [HttpPost("email")]
        [EnableRateLimiting("email-lookup")]
        public async Task<IActionResult> Email([FromBody] EmailRequestDto request)
        {
            var findEmail = await _authUseCase.ExecuteEmailAsync(request);
            return Ok(new { message = "Email encontrado correctamente.", email = findEmail.Email, username = findEmail.Username });
        }

        [HttpPost("refresh")]
        [EnableRateLimiting("refresh")]
        public async Task<IActionResult> Refresh()
        {
            var refreshToken = Request.Cookies["refresh_token"];

            if (string.IsNullOrWhiteSpace(refreshToken))
            {
                return Unauthorized(new { message = "No hay refresh token en la cookie." });
            }

            var session = await _authUseCase.ExecuteRefreshToken(new RefreshTokenRequestDto
            {
                RefreshToken = refreshToken
            }, new ClientInfoDto
            {
                IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString(),
                UserAgent = Request.Headers.UserAgent.ToString()
            });

            var expiresMinutesRaw = Environment.GetEnvironmentVariable("JWT_EXPIRYMINUTES");
            var expiresMinutes = int.TryParse(expiresMinutesRaw, out var value) ? value : 15;
            var accessExpiresAt = DateTime.UtcNow.AddMinutes(expiresMinutes);

            Response.Cookies.Append("access_token", session.AccessToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = accessExpiresAt
            });

            Response.Cookies.Append("refresh_token", session.RefreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = session.RefreshExpiresAt
            });

            return Ok(new { message = "Token renovado correctamente." });
        }

        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            var userId = GetUserId();
            var jti = User.FindFirst(JwtRegisteredClaimNames.Jti)?.Value;
            var exp = User.FindFirst(JwtRegisteredClaimNames.Exp)?.Value;

            if (!Guid.TryParse(jti, out var tokenId))
                return Unauthorized(new { message = "Token inválido." });

            if (!long.TryParse(exp, out var expUnix))
                return Unauthorized(new { message = "Token inválido." });

            var expiresAt = DateTimeOffset.FromUnixTimeSeconds(expUnix).UtcDateTime;
            var response = await _authUseCase.ExecuteLogoutAsync(userId, tokenId, expiresAt);

            Response.Cookies.Delete("access_token", new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict
            });

            Response.Cookies.Delete("refresh_token", new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict
            });

            return Ok(response);
        }

        private Guid GetUserId()
        {
            var sub = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
            if (!Guid.TryParse(sub, out var userId))
                throw new UnauthorizedAccessException("Token inválido.");

            return userId;
        }

    }
}
