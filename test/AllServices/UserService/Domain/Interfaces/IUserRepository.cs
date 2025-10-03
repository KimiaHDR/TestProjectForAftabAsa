using test.AllServices.UserService.Application.Contracts.Dtos;

namespace test.AllServices.UserService.Domain.Interfaces
{
    public interface IUserRepository
    {
        Task<Entities.User> GetUserByPhoneNumberAsync(string phoneNumber);
        Task<Entities.User> GetUserByEmailOrPhoneNumberAsync(string email, string phoneNumver);
        Task<Entities.User> GetUserByIdAsyncAsNoTracking(int id);
        Task CreateUserAsync(Entities.User user);
        Task UpdatePasswordAsync(Entities.User user, string password);
        Task UpdateCodeAsync(Entities.User user, string code, DateTime expier);
        Task DeleteUserAsync(int id);
        Task<List<GetUserListResultDto>> GetUsersList(GetUserListDto getUserListDto);
        Task<Entities.User> GetUserByVerifyPhoneCode(string code);
        //   Task<User> GetUserForLoginAsNoTracking(int id);
        Task UpdateConfirmedPhoneAsync(Entities.User user);





    }
}
