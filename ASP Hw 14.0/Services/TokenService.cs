using ASP_Hw_14._0.Data;
using ASP_Hw_14._0.DTO;
using ASP_Hw_14._0.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace ASP_Hw_14._0.Services
{
    public class TokenService : ITokenService
    {
        public readonly IConfiguration _configuration;

        public TokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<AccessTokenResult> CreateAccessTokenAsync(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email ?? ""),
                new Claim(ClaimTypes.Name, user.Name ?? "")
            };


            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256
                );

            var minutes = int.Parse(_configuration["Jwt:AccessTokenMinutes"] ?? "30");
            var expire = DateTime.UtcNow.AddMinutes(minutes);


            var jwt = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: expire,
                signingCredentials: credentials
                );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(jwt);


            return new AccessTokenResult
            {
                Token = tokenString,
                ExpiresAtUtc = expire
            };
        }

        public async Task<RefreshTokenResult> CreateRefreshTokenAsync(User user)
        {

            var bytes = RandomNumberGenerator.GetBytes(32);
            var refreshToken = Convert.ToBase64String(bytes);

            var days = int.Parse(_configuration["Jwt:RefreshTokenDays"] ?? "7");
            var expires = DateTime.UtcNow.AddDays(days);

            var entity = new RefreshToken
            {
                Token = refreshToken,
                ExpireAtUtc = expires,
                IsRevoke = false,
                UserId = user.Id
            };

            AppDbContext.RefreshTokens.Add(entity);

            return new RefreshTokenResult
            {
                Token = refreshToken,
                ExpireAtUtc = expires
            };
        }

        public async Task<AuthResponse?> RefreshAsync(string refreshToken)
        {
            var tokenEntity = AppDbContext.RefreshTokens
                .FirstOrDefault(x => x.Token == refreshToken);

            if (tokenEntity == null) return null;
            if (tokenEntity.IsRevoke) return null;
            if (tokenEntity.ExpireAtUtc <= DateTime.UtcNow) return null;

            // Получаем пользователя из списка
            var user = AppDbContext.Users.FirstOrDefault(u => u.Id == tokenEntity.UserId);

            if (user == null) return null; // если вдруг пользователь удалён

            var access = await CreateAccessTokenAsync(user);
            var refresh = await CreateRefreshTokenAsync(user);

            return new AuthResponse
            {
                Accesstoken = access.Token,
                AccessExpiresAtUtc = access.ExpiresAtUtc,
                RefreshToken = refresh.Token,
                RefreshExpiresAtUtc = refresh.ExpireAtUtc,
            };
        }

        public async Task<bool> RevokeAsync(string refreshToken)
        {
            var tokenEntity = AppDbContext.RefreshTokens
                .FirstOrDefault(x => x.Token == refreshToken);

            if (tokenEntity == null) return false;
            if (tokenEntity.IsRevoke) return false;
            if (tokenEntity.ExpireAtUtc <= DateTime.UtcNow) return false;

            tokenEntity.IsRevoke = true;

            return true;

        }
    }
}
