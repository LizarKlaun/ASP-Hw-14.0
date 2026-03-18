using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ASP_Hw_14._0.Services;
using ASP_Hw_14._0.Data;
using ASP_Hw_14._0.DTO;
using ASP_Hw_14._0.Model;

namespace ASP_Hw_14._0.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : Controller
    {
        private readonly ITokenService _tokenService;

        public AuthController(ITokenService tokenService)
        {
            _tokenService = tokenService;
        }


        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest dto)
        {
            if (AppDbContext.Users.Any(x => x.Email == dto.Email))
                return BadRequest("User already exists");

            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = dto.Email,
                Password = dto.Password // ⚠️ без хеша (для учебы)
            };

            AppDbContext.Users.Add(user);

            var access = await _tokenService.CreateAccessTokenAsync(user);
            var refresh = await _tokenService.CreateRefreshTokenAsync(user);

            return Ok(new
            {
                AccessToken = access.Token,
                RefreshToken = refresh.Token
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest dto)
        {
            var user = AppDbContext.Users
                .FirstOrDefault(x => x.Email == dto.Email && x.Password == dto.Password);

            if (user == null)
                return Unauthorized();

            var access = await _tokenService.CreateAccessTokenAsync(user);
            var refresh = await _tokenService.CreateRefreshTokenAsync(user);

            return Ok(new
            {
                AccessToken = access.Token,
                RefreshToken = refresh.Token
            });
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshRequest refreshRequest)
        {
            if (refreshRequest == null ||
                string.IsNullOrEmpty(refreshRequest.RefreshToken))
            {
                return BadRequest("Invalid refresh token.");
            }
            var response = await _tokenService
                .RefreshAsync(refreshRequest.RefreshToken);
            if (response == null)
            {
                return Unauthorized("Invalid or expired refresh token.");
            }
            return Ok(response);
        }

        [HttpPost("revoke")]
        public async Task<IActionResult> Revoke(RefreshRequest revokeRequest)
        {
            var succes = await _tokenService
                .RevokeAsync(revokeRequest.RefreshToken);
            if (!succes)
            {
                return NotFound();
            }
            return Ok();
        }
    }
}
