using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace test.AllServices.UserService.Infrastructure.Data.Config
{
    public class TokenValidationParams
    {
        private static TokenValidationParameters tokenValidationParameters;
        public static TokenValidationParameters GetInstance(JwtConfig jwtConfig)
        {
            if (tokenValidationParameters == null)
            {
                tokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    //ValidIssuer = myIssuer,
                    //ValidAudience = myAudience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtConfig.SecretKey)),
                    // TokenDecryptionKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtConfig.jwtPayloadEncKey))
                };
            }
            return tokenValidationParameters;
        }
    }
}
