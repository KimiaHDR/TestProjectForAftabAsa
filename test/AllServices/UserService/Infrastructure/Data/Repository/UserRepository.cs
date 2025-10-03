using test.AllServices.UserService.Application.Contracts.Dtos;
using Microsoft.EntityFrameworkCore;
using test.AllServices.CommonServices.Application.Services.Cryptography;
using test.AllServices.UserService.Domain.Entities;
using test.AllServices.UserService.Domain.Interfaces;
using test.DBContext;


namespace test.AllServices.UserService.Infrastructure.Data.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly DBTestProject db;
        public UserRepository(DBTestProject _db)
        {

            db = _db;
        }
        // ====== GET =======
        #region
        public async Task<User> GetUserByPhoneNumberAsync(string phoneNumber)
        {
            phoneNumber = Encrypt.EncryptData(phoneNumber);
            var user = await db.Users.FirstOrDefaultAsync(x => x.phoneNumber == phoneNumber);
            if (user == null)
            {
                return null;
            }
            return user;

        }
        public async Task<User> GetUserByEmailOrPhoneNumberAsync(string email, string phoneNumber)
        {
            email = Encrypt.EncryptData(email);
            phoneNumber = Encrypt.EncryptData(phoneNumber);
            var user = await db.Users.Where(x => x.email == email || x.phoneNumber == phoneNumber).FirstOrDefaultAsync();
            return user;
        }
        public async Task<User> GetUserByIdAsyncAsNoTracking(int id)
        {
            var user = await db.Users.AsNoTracking().Where(u => u.Id == id).FirstOrDefaultAsync();
            if (user == null)
                return null;
            user.firstname = Decrypt.DecryptData(user.firstname);
            user.lastname = Decrypt.DecryptData(user.lastname);
            user.email = Decrypt.DecryptData(user.email);
            user.phoneNumber = Decrypt.DecryptData(user.phoneNumber);
            return user;
        }
        //public async Task<User> GetUserForLoginAsNoTracking(int id)
        //{

        //    return await db.user.AsNoTracking().Where(u => u.Id == id).Select(u => new User
        //    {
        //        firstname = Decrypt.DecryptData(u.firstname),
        //        lastname = Decrypt.DecryptData(u.lastname),
        //        isAdmin = u.isAdmin,
        //        isContentProducer = u.isContentProducer,
        //        isCompany = u.isCompany,
        //        phoneNumber = u.phoneNumber,
        //        password = u.password,
        //    }).FirstOrDefaultAsync();
        //}
        public async Task<User> GetUserByVerifyPhoneCode(string code)
        {
            var user = db.Users.Where(u => u.VerifyPhoneCode == code).FirstOrDefault();
            return user;
        }
        #endregion

        public async Task CreateUserAsync(User user)
        {
            user.firstname = Encrypt.EncryptData(user.firstname);
            user.lastname = Encrypt.EncryptData(user.lastname);
            user.email = Encrypt.EncryptData(user.email);
            user.phoneNumber = Encrypt.EncryptData(user.phoneNumber);
            db.Users.Add(user);
            await db.SaveChangesAsync();
        }
        // =====UPDATE=======
        #region
        public async Task UpdatePasswordAsync(User user, string password)
        {
            db.Entry(user).State = EntityState.Detached;
            db.Attach(user);
            user.password = Hashing.HashPassword(password);
            await db.SaveChangesAsync();
        }
        public async Task UpdateConfirmedPhoneAsync(User user)
        {
            db.Entry(user).State = EntityState.Detached;
            db.Attach(user);
            user.IsConfirmedPhone = true;
            await db.SaveChangesAsync();
        }
        public async Task UpdateCodeAsync(User user, string code, DateTime expier)
        {
            db.Entry(user).State = EntityState.Detached;
            db.Attach(user);
            user.VerifyPhoneCode = Encrypt.EncryptData(code);
            user.ExpierPhoneCode = expier;
            await db.SaveChangesAsync();
        }
        #endregion
        public async Task DeleteUserAsync(int id)
        {
            var user = await db.Users.FindAsync(id);
            if (user != null)
            {
                db.Users.Remove(user);
                await db.SaveChangesAsync();
            }
        }
        //======GetUserList======
        #region
        //public async Task<User> GetUset(int id)
        //{
        //    var user = db.user.Select(u => new { u.email, u.phoneNumber, u.firstname });
        //}
        public IQueryable<User> UserFilter(GetUserListDto getUserListDto)
        {
            var userIQueryable = db.Users.AsQueryable();
            if (!string.IsNullOrEmpty(getUserListDto.Firstname))
                userIQueryable = userIQueryable.Where(u => u.firstname.Contains(getUserListDto.Firstname));
            if (!string.IsNullOrEmpty(getUserListDto.Lastname))
                userIQueryable = userIQueryable.Where(u => u.lastname.Contains(getUserListDto.Lastname));
            if (!string.IsNullOrEmpty(getUserListDto.Email))
                userIQueryable = userIQueryable.Where(u => u.email == getUserListDto.Email);
            if (!string.IsNullOrEmpty(getUserListDto.PhoneNumber))
                userIQueryable = userIQueryable.Where(u => u.phoneNumber == getUserListDto.PhoneNumber);
            if (getUserListDto.Role == 1)
                userIQueryable = userIQueryable.Where(u => u.isAdmin == true);
            if (getUserListDto.Role == 0)
                userIQueryable = userIQueryable.Where(u => u.isAdmin == false);
            return userIQueryable;
        }
        public IQueryable<GetUserListResultDto> UserPagination(int page, int PageNumber, IQueryable<GetUserListResultDto> userIQueryable)
        {
            userIQueryable = userIQueryable.Skip((PageNumber - 1) * page).Take(page);
            return userIQueryable;
        }
        public IQueryable<GetUserListResultDto> ApplySelect(IQueryable<User> userIQueryable)
        {
            //var query = userIQueryable.Select(u => u);
            //var query = userIQueryable.Select(u => new
            //{
            //    u.firstname,
            //    u.lastname,
            //    u.email
            //});

            //var query = userIQueryable.Select(u => new GetUserListResultDto
            //{
            //    Firstname = u.firstname,
            //    Lastname = u.lastname,
            //    Email = u.email,
            //    PhoneNumber = u.phoneNumber,
            //    isAdmin = u.isAdmin,
            //    isCompany = u.isCompany,
            //    isContentProducer = u.isContentProducer,

            //});
            var query = userIQueryable.Select(u => GetUserListResultDto.CreateForGetUserList(u.firstname, u.lastname,
                u.phoneNumber, u.email, u.isAdmin, u.isContentProducer, u.isCompany));

            return query;
        }
        public async Task<List<GetUserListResultDto>> GetUsersList(GetUserListDto getUserListDto)
        {
            var userIQueryable = UserFilter(getUserListDto);
            var query = ApplySelect(userIQueryable);
            query = UserPagination(getUserListDto.Page, getUserListDto.PageNumber, query);
            var users = await query.ToListAsync();
            return users;
        }

        #endregion
    }
}
