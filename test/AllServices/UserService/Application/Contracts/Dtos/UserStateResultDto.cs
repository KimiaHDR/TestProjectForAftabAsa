namespace test.AllServices.UserService.Application.Contracts.Dtos
{
    public class UserStateResultDto
    {
        public bool IsRobot { get; set; }
        public bool IsReadyToEnterPass { get; set; }
        public bool IsLogin { get; set; }
        public bool IsReadyToSendCode { get; set; }
        public bool IReadyToSetPass { get; set; }
    }
}
