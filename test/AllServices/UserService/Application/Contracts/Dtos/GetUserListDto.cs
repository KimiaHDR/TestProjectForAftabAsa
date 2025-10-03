namespace test.AllServices.UserService.Application.Contracts.Dtos
{
    public class GetUserListDto
    {
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public byte Role { get; set; }
        public int PageNumber { get; set; }
        public int Page { get; set; }

    }
}
