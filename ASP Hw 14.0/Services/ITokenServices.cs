using ASP_Hw_14._0.Data;
using ASP_Hw_14._0.DTO;
using ASP_Hw_14._0.Model;

namespace ASP_Hw_14._0.Services
{
    public interface ITokenService
    {
        Task<AccessTokenResult> CreateAccessTokenAsync(User user);
        Task<RefreshTokenResult> CreateRefreshTokenAsync(User user);
        Task<AuthResponse?> RefreshAsync(string refreshToken);
        Task<bool> RevokeAsync(string refreshToken);
    }
}
