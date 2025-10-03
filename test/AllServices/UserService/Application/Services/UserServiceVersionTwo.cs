using test.AllServices.CommonServices.Application.Contracts.Dtos;
using test.AllServices.CommonServices.Application.Services;
using test.AllServices.CommonServices.Domain.Config;
using System.Net.Mail;
using System.Net;
using test.AllServices.CommonServices.Application.Services.Cryptography;
using test.AllServices.UserService.Domain.Entities;
using test.AllServices.UserService.Domain.Interfaces;
using test.AllServices.UserService.Infrastructure.Data.Config;
using test.AllServices.UserService.Application.Contracts.Dtos;

namespace test.AllServices.UserService.Application.Services
{
    public class UserServiceVersionTwo
    {
        private readonly IUserRepository userRepository;
        private readonly TokenGeneration tokenGeneration;
        private readonly CookieManager cookieManager;
        private readonly ITokenRepository tokenRepository;
        public UserServiceVersionTwo(IUserRepository _userRepository, TokenGeneration _tokenGeneration, CookieManager _cookieManager, ITokenRepository _tokenRepository)

        {
            userRepository = _userRepository;
            tokenGeneration = _tokenGeneration;
            cookieManager = _cookieManager;
            tokenRepository = _tokenRepository;
        }
        public async Task<ResultDto<UserStateResultDto>> LoginWhitPhone(LoginWithPhoneDto loginWithPhoneDto, HttpResponse response)
        {
            //TODO: captcha
            UserStateResultDto userStateResultDto = new UserStateResultDto();
            var user = await userRepository.GetUserByPhoneNumberAsync(loginWithPhoneDto.Email);
            if (user == null)
            {
                user = new User()
                {
                    email = loginWithPhoneDto.Email,
                };
                await userRepository.CreateUserAsync(user);
                await SendCodeAndGenerateVerifyToken(user.Id, user.email, user, userStateResultDto, response);
                return ResultDto<UserStateResultDto>.CreatWithData(true, userStateResultDto);

            }
            else if (!user.IsConfirmedPhone)
            {
                await SendCodeAndGenerateVerifyToken(user.Id, user.phoneNumber, user, userStateResultDto, response);
                return ResultDto<UserStateResultDto>.CreatWithData(true, userStateResultDto);

            }
            else if (user.password == null)
            {
                await SendCodeAndGenerateVerifyToken(user.Id, user.phoneNumber, user, userStateResultDto, response);
                return ResultDto<UserStateResultDto>.CreatWithData(true, userStateResultDto);

            }
            userStateResultDto.IsReadyToEnterPass = true;
            JwtClaimsDto jwtClaimsDto = new JwtClaimsDto()
            {
                Id = user.Id,
                Type = TokenType.EnterPass.ToString(),
                JwtExpireMinutes = Setting.cookieOptionList.EnterPass.expierMinuts,
            };
            var tokenString = tokenGeneration.jwtGenerator(jwtClaimsDto);
            cookieManager.AddCookie(Setting.cookieOptionList.EnterPass, tokenString, response);
            return ResultDto<UserStateResultDto>.CreatWithData(true, userStateResultDto);
        }
        public async Task<UserStateResultDto> SendCode(UserStateResultDto userStateResultDto, User user, string type)
        {
            Random rand = new Random();
            string code;

            code = rand.Next(10000, 100000).ToString();
            user.VerifyPhoneCode = code;
            await userRepository.UpdateCodeAsync(user, code, tokenGeneration.TokenExpierTime(type));
            userStateResultDto.IsReadyToSendCode = true;
            string email = Decrypt.DecryptData(user.email);
            MailMessage mailMessage = new MailMessage("heidari.kimia2003@gmail.com", email);
            mailMessage.Subject = "تایید حساب کاربری";
            mailMessage.IsBodyHtml = true;
            mailMessage.Body = code;
            SmtpClient smtpClient = new SmtpClient("smtp.gmail.com", 587);//465
            smtpClient.EnableSsl = true;//ramznegari/security
            smtpClient.Credentials = new NetworkCredential("heidari.kimia2003@gmail.com", "lwiqupmgjfxiueiq");
            smtpClient.Send(mailMessage);
            return userStateResultDto;
        }
        public async Task<ResultDto<UserStateResultDto>> VerifyPhone(VerifyPhoneDto verifyPhoneDto, HttpResponse response, HttpContext httpContext)
        {
            UserStateResultDto userStateResultDto = new UserStateResultDto();
            var userId = PanelIdentityService.ReturnEntityId(httpContext);
            var user = await userRepository.GetUserByIdAsyncAsNoTracking(userId);
            if (Decrypt.DecryptData(user.VerifyPhoneCode) != verifyPhoneDto.VerifyCode)
            {
                throw new Exception("Invalid input");
            }
            await userRepository.UpdateConfirmedPhoneAsync(user);
            userStateResultDto.IReadyToSetPass = true;
            cookieManager.DeleteCookie(Setting.cookieOptionList.VerifyPhone.name, response);
            JwtClaimsDto jwtClaimsDto = new JwtClaimsDto()
            {
                Id = user.Id,
                Type = TokenType.SetPass.ToString(),
                JwtExpireMinutes = Setting.cookieOptionList.SetPass.expierMinuts
            };
            var tokenString = tokenGeneration.jwtGenerator(jwtClaimsDto);
            cookieManager.AddCookie(Setting.cookieOptionList.SetPass, tokenString, response);
            return ResultDto<UserStateResultDto>.CreatWithData(true, userStateResultDto);
        }
        public async Task<ResultDto<UserForLoginResultDto>> SetPass(SetPasswordDto setPasswordDto, HttpContext httpContext, HttpResponse response)
        {
            UserStateResultDto userStateResultDto = new UserStateResultDto();
            var userId = PanelIdentityService.ReturnEntityId(httpContext);
            var user = await userRepository.GetUserByIdAsyncAsNoTracking(userId);
            await userRepository.UpdatePasswordAsync(user, setPasswordDto.Password);
            cookieManager.DeleteCookie(Setting.cookieOptionList.SetPass.name, response);
            var userForLogin = await FinalizeLogin(userStateResultDto, user, response);
            return ResultDto<UserForLoginResultDto>.CreatWithMessageAndData(true, "Login seccussful", userForLogin);
        }
        public async Task<UserForLoginResultDto> FinalizeLogin(UserStateResultDto userStateResultDto, User user, HttpResponse response)
        {
            UserForLoginResultDto userForLogin = new UserForLoginResultDto()
            {
                Firstname = user.firstname,
                Lastname = user.lastname,
                IsAdmin = user.isAdmin,
                isCompany = user.isCompany,
                IsContentProducer = user.isContentProducer,
                PhoneNumber = user.phoneNumber,
            };
            userStateResultDto.IsLogin = true;
            userForLogin.userStateResultDto = userStateResultDto;
            await CreateAccessAndRefreshCookie(user.Id, userForLogin, response);
            return userForLogin;
        }
        public async Task CreateAccessAndRefreshCookie(int userId, UserForLoginResultDto userForLogin, HttpResponse response)
        {
            JwtClaimsDto jwtClaimsDto = new JwtClaimsDto()
            {
                Id = userId,
                IsAdmin = userForLogin.IsAdmin,
                IsCompany = userForLogin.isCompany,
                IsUser = userForLogin.isUser,
                IsContentProducer = userForLogin.IsContentProducer,
                Type = TokenType.AccessToken.ToString(),
                JwtExpireMinutes = Setting.cookieOptionList.Access.expierMinuts

            };
            var tokenString = tokenGeneration.jwtGenerator(jwtClaimsDto);
            var refreshToken = await tokenGeneration.CreateAndAddRefreshToken(userId);
            cookieManager.AddCookie(Setting.cookieOptionList.Access, tokenString, response);
            cookieManager.AddCookie(Setting.cookieOptionList.Refresh, refreshToken.RrfreshTokenString, response);
            userForLogin.RefreshTokenExpier = refreshToken.ExpierTime;
            userForLogin.AccessTokenExpier = DateTime.Now.AddMinutes(jwtClaimsDto.JwtExpireMinutes);
        }
        public async Task<string> GetVerifyPhoneCode(string code)
        {
            return Decrypt.DecryptData(code);
        }
        public async Task<ResultDto<UserForLoginResultDto>> GetProfile(HttpRequest request, HttpContext httpContext, int roleId)
        {
            var userId = PanelIdentityService.CheckRoleIdAndReturnEntityId(roleId, httpContext);
            if (userId == null)
            {
                throw new Exception("Access Denied");
            }
            var user = await userRepository.GetUserByIdAsyncAsNoTracking(userId);
            if (user.firstname == null)
            {
                user.firstname = "کاربر";
            }
            if (user.lastname == null)
            {
                user.lastname = "عزیز";
            }
            UserForLoginResultDto userForLogin = new UserForLoginResultDto()
            {
                Firstname = user.firstname,
                Lastname = user.lastname,
                PhoneNumber = user.phoneNumber,
                IsAdmin = user.isAdmin,
                isCompany = user.isCompany,
                IsContentProducer = user.isContentProducer,
            };
            return ResultDto<UserForLoginResultDto>.CreatWithData(true, userForLogin);
        }
        public async Task<ResultDto<UserForLoginResultDto>> EnterPass(EnterPassDto enterPassDto, HttpContext httpContext, HttpResponse response)
        {
            UserStateResultDto userStateResultDto = new UserStateResultDto();
            var userId = PanelIdentityService.ReturnEntityId(httpContext);
            var user = await userRepository.GetUserByIdAsyncAsNoTracking(userId);
            if (user.password != Hashing.HashPassword(enterPassDto.Password))
            {
                throw new Exception("incorrect password");
            }
            cookieManager.DeleteCookie(Setting.cookieOptionList.EnterPass.name, response);
            var userForLogin = await FinalizeLogin(userStateResultDto, user, response);
            return ResultDto<UserForLoginResultDto>.CreatWithMessageAndData(true, "Login seccussful", userForLogin);
        }
        public async Task<UserStateResultDto> SendCodeAndGenerateVerifyToken(int userId, string email
            , User user, UserStateResultDto userStateResultDto, HttpResponse response)
        {
            JwtClaimsDto jwtClaimsDto = new JwtClaimsDto()
            {
                Email = email,
                Id = userId,
                Type = TokenType.VerifyPhone.ToString(),
                JwtExpireMinutes = Setting.cookieOptionList.VerifyPhone.expierMinuts,
            };
            tokenGeneration.VerifyPhoneGenerator(jwtClaimsDto, response);
            return await SendCode(userStateResultDto, user, jwtClaimsDto.Type);

        }
    }

}
