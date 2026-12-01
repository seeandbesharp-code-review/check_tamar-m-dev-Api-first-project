using Zxcvbn;
using entiti;
using repository;
namespace service
{
    public class UserService : IUserService
    {
        IUserRepository userData;
        public UserService(IUserRepository userData)
        {
            this.userData = userData;
        }
        public async Task<User> GetUsersById(int id)
        {
            return await userData.GetUsersById(id);
        }

        public async Task<User> CreateUser(User user)
        {
            return await userData.CreateUser(user);
        }

        public async Task<User> LoginUser(User logUser)
        {
            return await userData.LoginUser(logUser);
        }

        public async Task ChangeUser(User user)
        {
            await userData.ChangeUser(user);
        }
    }


}