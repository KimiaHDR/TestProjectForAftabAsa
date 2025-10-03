using test.AllServices.CommonServices.Application.Contracts.Dtos;

namespace test.AllServices.UserService.Application.Contracts.Dtos
{
    public class LoginResultDto : ResultDto
    {
        public DateTime RefreshTokenExpier { get; set; }
        public DateTime AccessTokenExpier { get; set; }
        public static LoginResultDto createWithMessageAndTokenExpier(DateTime refreshTokenExpier, DateTime accessTokenExpier, string message, bool isSuccess)
        {
            return new LoginResultDto
            {
                RefreshTokenExpier = refreshTokenExpier,
                AccessTokenExpier = accessTokenExpier,
                IsSuccess = isSuccess,
                Message = message
            };

        }
    }
}
