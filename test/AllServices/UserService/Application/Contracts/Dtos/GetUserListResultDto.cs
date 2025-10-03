using test.AllServices.CommonServices.Application.Services.Cryptography;

namespace test.AllServices.UserService.Application.Contracts.Dtos
{
    public class GetUserListResultDto
    {
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public bool isAdmin { get; set; }
        public bool isContentProducer { get; set; }
        public bool isCompany { get; set; }
        public static GetUserListResultDto CreateForGetUserList(string firstname, string lastname,
            string phoneNumber, string email, bool isAdmin, bool isContentProducer, bool isCompany)
        {
            var userList = new GetUserListResultDto();
            userList.Firstname = Decrypt.DecryptData(firstname);
            userList.Lastname = Decrypt.DecryptData(lastname);
            userList.PhoneNumber = Decrypt.DecryptData(phoneNumber);
            userList.Email = Decrypt.DecryptData(email);
            userList.isContentProducer = isContentProducer;
            userList.isAdmin = isAdmin;
            userList.isCompany = isCompany;

            return userList;

        }
    }
}
