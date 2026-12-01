using entiti;
using Zxcvbn;
namespace service
{
    public class PasswordService : IPasswordService
    {
        public Task<int> CheckPassword(string password)
        {
            return Task.FromResult(Core.EvaluatePassword(password).Score);
        }
    }
}
