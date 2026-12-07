using Auth.Application.Dtos.Users;
using Auth.Application.Ports.In;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;

namespace Auth.Api.Controllers
{
    [ApiController]
    [Route("api/v1/profiles")]
    public class ProfilesController(IUsersUseCase usersUseCase) : ControllerBase
    {
        private readonly IUsersUseCase _usersUseCase = usersUseCase;

        [HttpGet("me")]
        [Authorize]
        public async Task<IActionResult> GetMyProfile()
        {
            var userId = GetUserId();
            var response = await _usersUseCase.ExecuteGetUserByIdAsync(userId);
            return Ok(response);
        }

        [HttpGet("{id:guid}")]
        [Authorize]
        public async Task<IActionResult> GetUserById(Guid id)
        {
            var response = await _usersUseCase.ExecuteGetUserByIdAsync(id);
            return Ok(response);
        }

        [HttpPut("me/credentials")]
        [Authorize]
        public async Task<IActionResult> UpdateMyCredentials([FromBody] UpdateCredentialsRequestDto request)
        {
            var userId = GetUserId();
            var response = await _usersUseCase.ExecuteUpdateCredentialsAsync(userId, request);
            return Ok(response);
        }

        [HttpDelete("me")]
        [Authorize]
        public async Task<IActionResult> DeleteMyAccount()
        {
            var userId = GetUserId();
            var response = await _usersUseCase.ExecuteDeleteMyAccountAsync(userId);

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
