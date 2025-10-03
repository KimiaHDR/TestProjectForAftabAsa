using test.AllServices.UserService.Domain.Entities;

namespace test.AllServices.UserService.Domain.Interfaces
{
    public interface ITokenRepository
    {
        Task AddRefreshToken(RefreshToken refreshToken);
        Task<int> GetUserId(string refreshTokenString);
    }
}
