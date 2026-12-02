using entiti;
using Zxcvbn;
namespace service
{
    public class PasswordService : IPasswordService
    {
        public Task<int> CheckPassword(string password)
        {
            //The assignment asks to keep the password strength parameter in appsettings and read it with IConfiguration, not to write it in the code
            return Task.FromResult(Core.EvaluatePassword(password).Score);
        }
    }
}
