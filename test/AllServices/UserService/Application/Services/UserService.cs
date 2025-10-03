using test.AllServices.CommonServices.Application.Contracts.Dtos;
using test.AllServices.CommonServices.Domain.Config;
using test.AllServices.UserService.Domain.Entities;
using test.AllServices.CommonServices.Application.Services.Cryptography;
using test.AllServices.UserService.Application.Contracts.Dtos;
using test.AllServices.UserService.Domain.Interfaces;

namespace test.AllServices.UserService.Application.Services
{
    public class UserService
    {
        private readonly IUserRepository userRepository;
        private readonly TokenGeneration tokenGeneration;
        private readonly CookieManager cookieManager;
        private readonly ITokenRepository tokenRepository;



        public UserService(IUserRepository _userRepository, TokenGeneration _tokenGeneration, CookieManager _cookieManager, ITokenRepository _tokenRepository)

        {
            userRepository = _userRepository;
            tokenGeneration = _tokenGeneration;
            cookieManager = _cookieManager;
            tokenRepository = _tokenRepository;
        }
        public async Task<ResultDto<object>> Register(UserRegisterDto userRegisterDto)
        {
            if (userRegisterDto.PhoneNumber.Length < 10)
                throw new Exception("phone number is incorrect");
            if (await userRepository.GetUserByEmailOrPhoneNumberAsync(userRegisterDto.email, userRegisterDto.PhoneNumber) != null)
                throw new Exception("you have an account whith this phone number or email");

            var user = new User()
            {
                firstname = userRegisterDto.firstname,
                lastname = userRegisterDto.lastname,
                email = userRegisterDto.email,
                phoneNumber = userRegisterDto.PhoneNumber,
                password = Hashing.HashPassword(userRegisterDto.Password),
                isAdmin = userRegisterDto.isAdmin,
                isCompany = userRegisterDto.isCompany,
                isContentProducer = userRegisterDto.isContentProducer
            };
            await userRepository.CreateUserAsync(user);
            return ResultDto<object>.CreatWithMessage(true, "Register seccussful");

        }
        public async Task<LoginResultDto> Login(UserLoginDto userLoginDto, HttpResponse response)
        {
            var user = await userRepository.GetUserByPhoneNumberAsync(userLoginDto.phoneNumber);
            if (user == null)
            {
                throw new Exception("phone number dosen't exist");
            }
            if (Hashing.HashPassword(userLoginDto.password) != user.password)
            {
                throw new Exception("your password is incorrect");
            }
            //// چک کن
            JwtClaimsDto jwtClaimsDto = new JwtClaimsDto()
            {

            };
            var tokenString = tokenGeneration.jwtGenerator(jwtClaimsDto);
            var refreshTokenString = tokenGeneration.RefreshTokenGenerator();
            var refreshToken = new RefreshToken()
            {
                UserId = user.Id,
                RrfreshTokenString = (await refreshTokenString).Insert(33, Setting.RefreshTokenKey),
                CreatedTime = DateTime.Now,
                ExpierTime = DateTime.Now.AddMinutes(Setting.cookieOptionList.Refresh.expierMinuts)
            };
            tokenRepository.AddRefreshToken(refreshToken);
            cookieManager.AddCookie(Setting.cookieOptionList.Access, tokenString, response);
            cookieManager.AddCookie(Setting.cookieOptionList.Refresh, await refreshTokenString, response);
            var accessTokenExpier = DateTime.Now.AddMinutes(Setting.cookieOptionList.Access.expierMinuts);
            return LoginResultDto.createWithMessageAndTokenExpier(refreshToken.ExpierTime, accessTokenExpier, "Login successful", true);
        }

        public async Task NewRefreshToken(HttpRequest request)
        {
            var token = request.Cookies["refresh"];
            token = token.Insert(33, Setting.RefreshTokenKey);
            if (token == null)
            {
                throw new Exception("Access Denied");
            }
            var refreshTokenString = await tokenGeneration.RefreshTokenGenerator();
            var newRefreshToken = new RefreshToken()
            {
                UserId = await tokenRepository.GetUserId(refreshTokenString),
                RrfreshTokenString = refreshTokenString.Insert(33, Setting.RefreshTokenKey),
                CreatedTime = DateTime.Now,
                ExpierTime = DateTime.Now.AddMinutes(Setting.cookieOptionList.Refresh.expierMinuts)
            };
            if (newRefreshToken.UserId == 0)
                throw new Exception("Access Denied");
            await tokenRepository.AddRefreshToken(newRefreshToken);

        }
        public async Task<ResultDto<List<GetUserListResultDto>>> GetUserList(GetUserListDto getUserListDto)
        {
            var users = await userRepository.GetUsersList(getUserListDto);
            if (users == null)
                return ResultDto<List<GetUserListResultDto>>.CreatWithMessage(true, "user not found");
            return ResultDto<List<GetUserListResultDto>>.CreatWithData(true, users);
        }

    }

}



