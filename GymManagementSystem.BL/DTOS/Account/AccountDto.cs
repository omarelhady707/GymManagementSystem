using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace GymManagementSystem.BLL.DTOS.Account
{
    public class AccountDto
    {

        [Required(ErrorMessage = "Email Is Required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
        [Required]
        //[PasswordPropertyText]
        public string Password { get; set; }
        public bool RememberMe { get; set; } = false;
    }
}
