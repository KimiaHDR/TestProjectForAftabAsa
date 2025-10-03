namespace test.AllServices.UserService.Application.Contracts.Dtos
{
    public class UserForLoginResultDto
    {
        public int Id { get; set; }
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public DateTime RefreshTokenExpier { get; set; }
        public DateTime AccessTokenExpier { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsContentProducer { get; set; }
        public bool isCompany { get; set; }
        public bool isUser { get; set; } = true;
        public string PhoneNumber { get; set; }
        public string Password { get; set; }
        public UserStateResultDto userStateResultDto { get; set; }

    }
}
