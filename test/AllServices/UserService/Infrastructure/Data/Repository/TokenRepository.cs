using Microsoft.EntityFrameworkCore;
using test.AllServices.UserService.Domain.Entities;
using test.AllServices.UserService.Domain.Interfaces;
using test.DBContext;

namespace test.AllServices.UserService.Infrastructure.Data.Repository
{
    public class TokenRepository : ITokenRepository
    {
        private readonly DBTestProject db;
        public TokenRepository(DBTestProject _db)
        {

            db = _db;
        }
        public async Task AddRefreshToken(RefreshToken refreshToken)
        {

            db.Add(refreshToken);
            await db.SaveChangesAsync();

        }
        public async Task<int> GetUserId(string refreshTokenString)
        {
            var userRefreshToken = await db.RefreshTokens.Where(x => x.RrfreshTokenString == refreshTokenString).FirstOrDefaultAsync();
            if (userRefreshToken != null)
            {
                return userRefreshToken.UserId;
            }
            return 0;

        }
    }
}
