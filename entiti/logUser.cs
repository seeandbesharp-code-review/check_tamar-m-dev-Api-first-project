using System.ComponentModel.DataAnnotations;
namespace entiti
{
    //In C#, class names are PascalCase: LogUser
    public class logUser
    {
        [EmailAddress,Required]
        //In C#, properties are written in PascalCase: Email
        public string email { get; set; }
        [Required]
        //In C#, properties are written in PascalCase: Password
        public string password { get; set; }
    }
}
