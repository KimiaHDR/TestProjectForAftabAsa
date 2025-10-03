using test.AllServices.UserService.Domain.Interfaces.UserDirectory.Role;
using test.AllServices.UserService.Infrastructure.Data.Config;


namespace test.AllServices.UserService.Application.Contracts.Dtos
{
    public class JwtClaimsDto : IRole, IAdminRole
    {
        public int Id { set; get; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Type { get; set; } = TokenType.AccessToken.ToString();
        public bool IsCompany { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsContentProducer { get; set; }
        public bool IsUser { get; set; }
        public int JwtExpireMinutes { get; set; }
        public bool IsConfirmed { set; get; }
    }
}
