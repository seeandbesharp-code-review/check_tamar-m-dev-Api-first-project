using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DTOs
{
    public record DtoUser(string Name, [EmailAddress][Required] string Email);
    public record DtoLoginUser([EmailAddress, Required] string Email, [Required] string Password);
    public record DtoUserById(string Name, [EmailAddress][Required] string Email, string Password) : DtoUser(Name, Email);
}

