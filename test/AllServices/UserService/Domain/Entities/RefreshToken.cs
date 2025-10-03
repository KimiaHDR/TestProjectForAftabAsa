using System.ComponentModel.DataAnnotations.Schema;

namespace test.AllServices.UserService.Domain.Entities
{
    public class RefreshToken
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }
        public string RrfreshTokenString { get; set; }
        public DateTime ExpierTime { get; set; }
        public DateTime CreatedTime { get; set; }
    }
}
