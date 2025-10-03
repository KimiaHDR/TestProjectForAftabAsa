using test.AllServices.CommonServices.Application.Services;
using test.AllServices.CommonServices.Domain.Config;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using test.AllServices.UserService.Domain.Interfaces.UserDirectory.Role;
using test.AllServices.UserService.Infrastructure.Data.Config;
using test.AllServices.UserService.Application.Contracts.Dtos;
using test.AllServices.UserService.Domain.Entities;
using test.AllServices.UserService.Infrastructure.Data.Config.User;
using test.AllServices.UserService.Domain.Interfaces;

namespace test.AllServices.UserService.Application.Services
{
    public class TokenGeneration
    {
        private readonly ITokenRepository _tokenRepository;
        private readonly CookieManager _cookieManager;


        public TokenGeneration(ITokenRepository tokenRepository, CookieManager cookieManager)
        {
            _tokenRepository = tokenRepository;
            _cookieManager = cookieManager;
        }
        public string jwtGenerator(JwtClaimsDto jwtDto)
        {

            var claims = getClaimesAsync(jwtDto);
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtConfig.SecretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            //generate jwt
            var token = new JwtSecurityToken(
            issuer: JwtConfig.Issuer,
            audience: JwtConfig.Audience,
            claims: claims,
            expires: TokenExpierTime(jwtDto.Type),
            signingCredentials: credentials
            );
            //convert token to string
            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
            return tokenString;
        }
        private List<Claim> getClaimesAsync(JwtClaimsDto jwtDto)
        {
            //tokenJti = Guid.NewGuid().ToString();
            List<Claim> claims = new List<Claim>()
            {
               new Claim(ClaimTypes.NameIdentifier,jwtDto.Id.ToString()),
               new Claim(ClaimType.Type.ToString(),jwtDto.Type),
               new Claim(ClaimTypes.Role, IRoleEnum. IsUser.ToString()),
            //new Claim(JwtRegisteredClaimNames.Jti,tokenJti),
            };
            if (jwtDto.Type == TokenType.AccessToken.ToString())
            {
                //claims.Add(new Claim(ClaimTypes.Email, jwtDto.user_email));
                //claims.Add(new Claim("first_name", jwtDto.user_first_name));
                //claims.Add(new Claim("last_name", jwtDto.user_last_name));
                //claims.Add(new Claim("user_username", jwtDto.user_username));
                //claims.Add(new Claim("lang_lfirst_name", jwtDto.user_lang_first_name));
                //claims.Add(new Claim("lang_last_name", jwtDto.user_lang_last_name));
                //claims.Add(new Claim("startAt", DateTime.Now.ToString("MM / dd / yyyy HH: mm:ss")));
                //claims.Add(new Claim("expireAt", DateTime.Now.AddMinutes(jwtDto.jwtExpireMinutes).ToString("MM / dd / yyyy HH: mm:ss")));
                if (jwtDto.IsAdmin)
                {
                    claims.Add(new Claim(ClaimTypes.Role, IRoleEnum.IsAdmin.ToString()));
                }
                if (jwtDto.IsCompany)
                {
                    claims.Add(new Claim(ClaimTypes.Role, IRoleEnum.IsCompany.ToString()));
                }

                if (jwtDto.IsContentProducer)
                {
                    claims.Add(new Claim(ClaimTypes.Role, IRoleEnum.IsContentProducer.ToString()));
                }

                if (jwtDto.IsConfirmed)
                {
                    //claims.Add(new Claim("isConfirmed", jwtDto.isConfirmed == true ? "true" : "false"));
                }
            }
            else if (jwtDto.Type == TokenType.RefreshToken.ToString())
            {
                //claims.Add(new Claim("startAt", DateTime.Now.ToString("MM / dd / yyyy HH: mm:ss")));
                //claims.Add(new Claim("expireAt", DateTime.Now.AddMinutes(jwtDto.jwtExpireMinutes).ToString("MM / dd / yyyy HH: mm:ss")));
            }
            //else if (jwtDto.Type == TokenType.emailverification.ToString())
            //{
            //    claims.Add(new Claim(ClaimTypes.Email, jwtDto.Email));
            //}
            //else if (jwtDto.Type == TokenType.verifyPhone.ToString())
            //{
            //    claims.Add(new Claim(ClaimTypes.MobilePhone, jwtDto.MobilePhone));
            //}
            return claims;
        }
        public string GeneratString()
        {

            byte[] randomBytes = new byte[64];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(randomBytes);
            }
            string refreshTokenString = Convert.ToBase64String(randomBytes);
            return refreshTokenString;
        }
        public async Task<string> RefreshTokenGenerator()
        {
            string refreshTokenString;

            do
            {
                refreshTokenString = GeneratString();
            }
            while (await _tokenRepository.GetUserId(refreshTokenString) != 0);

            return refreshTokenString;
        }
        public DateTime TokenExpierTime(string tokenType)
        {
            if (tokenType == TokenType.AccessToken.ToString())
                return DateTime.Now.AddMinutes(Setting.cookieOptionList.Access.expierMinuts);
            if (tokenType == TokenType.RefreshToken.ToString())
                return DateTime.Now.AddMinutes(Setting.cookieOptionList.Refresh.expierMinuts);
            if (tokenType == TokenType.VerifyPhone.ToString())
                return DateTime.Now.AddMinutes(Setting.cookieOptionList.VerifyPhone.expierMinuts);
            if (tokenType == TokenType.VerifyEmail.ToString())
                return DateTime.Now.AddMinutes(Setting.cookieOptionList.VerifyEmail.expierMinuts);
            return DateTime.Now;
        }
        public void VerifyPhoneGenerator(JwtClaimsDto jwtClaimsDto, HttpResponse response)
        {
            var tokenString = jwtGenerator(jwtClaimsDto);
            _cookieManager.AddCookie(Setting.cookieOptionList.VerifyPhone, tokenString, response);
        }
        public async Task<RefreshToken> CreateAndAddRefreshToken(int userId)
        {
            var refreshTokenString = await RefreshTokenGenerator();
            var refreshToken = new RefreshToken()
            {
                UserId = userId,
                RrfreshTokenString = refreshTokenString.Insert(33, Setting.RefreshTokenKey),
                CreatedTime = DateTime.Now,
                ExpierTime = DateTime.Now.AddMinutes(Setting.cookieOptionList.Refresh.expierMinuts)
            };
            await _tokenRepository.AddRefreshToken(refreshToken);
            return refreshToken;
        }
        public async Task CreateNewRefreshToken(HttpRequest request, HttpContext httpContext)
        {
            var token = request.Cookies["refresh"];
            if (token == null)
            {
                throw new Exception("Access Denied");
            }
            var userId = PanelIdentityService.ReturnEntityId(httpContext);
            var newRefreshToken = await CreateAndAddRefreshToken(userId);
        }

    }
}
