using test.AllServices.UserService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace test.DBContext
{
    public class DBTestProject : DbContext
    {
        public DBTestProject(DbContextOptions<DBTestProject> options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
    }
    
}
