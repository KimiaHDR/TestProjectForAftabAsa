using test.AllServices.UserService.Infrastructure.Data.Config;

namespace test.AllServices.CommonServices.Domain.Config
{
    public class Setting
    {
        public static JwtConfig jwtConfig { get; set; }
        public static CookieOptionList cookieOptionList;
        public static EncryptionKey encryptKeys { get; set; }
        public static string RefreshTokenKey { get; set; }
        public static string Domain { get; set; }
    }
}
