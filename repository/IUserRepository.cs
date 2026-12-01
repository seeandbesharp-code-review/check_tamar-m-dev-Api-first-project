using entiti;

namespace repository
{
    public interface IUserRepository
    {
        Task ChangeUser(User user);
        Task<User> CreateUser(User user);
        Task<User> GetUsersById(int id);
        Task<User> LoginUser(User logUser);
    }
}