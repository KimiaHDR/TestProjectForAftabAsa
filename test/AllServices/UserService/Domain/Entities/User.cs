namespace test.AllServices.UserService.Domain.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string email { get; set; }
        public string phoneNumber { get; set; }
        public string firstname { get; set; }
        public string lastname { get; set; }
        public string password { get; set; }
        public bool isAdmin { get; set; }
        public bool isContentProducer { get; set; }
        public bool isCompany { get; set; }
        public bool IsConfirmedPhone { get; set; }
        public bool IsConfirmedEmail { get; set; }
        public DateTime ConfirmedEmailTime { get; set; }
        public DateTime ConfirmedPhoneTime { get; set; }
        public string VerifyPhoneCode { get; set; }
        public string VerifyEmailCode { get; set; }
        public DateTime ExpierEmailCode { get; set; }
        public DateTime ExpierPhoneCode { get; set; }

       
    }
}
