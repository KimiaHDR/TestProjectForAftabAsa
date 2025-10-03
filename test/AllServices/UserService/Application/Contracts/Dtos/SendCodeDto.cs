namespace test.AllServices.UserService.Application.Contracts.Dtos
{
    public class SendCodeDto
    {
        public string code { get; set; }
        public UserStateResultDto userStateResultDto { get; set; }
    }
}
