namespace test.AllServices.UserService.Infrastructure.Data.Config
{
    public class JwtConfig
    {
        public static string SecretKey { get; set; }
        public static string Issuer { get; set; }
        public static string Audience { get; set; }

    }
}
