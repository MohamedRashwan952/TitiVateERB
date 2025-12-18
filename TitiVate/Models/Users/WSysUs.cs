using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TitiVat.Models;

namespace TitiVat.Entities
{

    public class WSysUs
    {
        public int ID { get; set; }
        public int EmpID { get; set; }
        public string Email { get; set; } // لم يعد nullable
        public string UserName { get; set; }
        public string Passsword { get; set; }
        public bool Active { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime LastUpdate { get; set; }
        public string? ResetPasswordToken { get; set; }
        public DateTime? ResetPasswordExpiry { get; set; }
        [ForeignKey("EmpID")]
        public Profile? ProfileDB { get; set; }
    }
    public class RegistrationViweModel
    {
        [Required(ErrorMessage = "اختر الموظف")]
        public int EmpID { get; set; }

        [Required(ErrorMessage = "Please Enter Your User Name")]
        [MaxLength(50, ErrorMessage = "Maximum Allowed is 50 Characters.")]
        public string? UserName { get; set; }



        [Required(ErrorMessage = "Please Enter Your Passsword")]
        [DataType(DataType.Password)]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$", ErrorMessage = "Password must contain at least 8 characters, an uppercase letter, a lowercase letter, a number, and a special symbol.")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters long.")]
        public string? Passsword { get; set; }


        [Compare("Passsword", ErrorMessage = "Please Connfirm Your Passsword")]
        public string? ConnfirmPasssword { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? LastUpdate { get; set; }

        public bool Active { get; set; } = true;

        [ForeignKey("EmpID")]
        public Profile? Profile { get; set; }
    }
    public class LoginViweModel
    {
        [Required(ErrorMessage = "Please Enter Your Email")]
        [MaxLength(200, ErrorMessage = "Maximum Allowed is 200 Characters.")]
        public string? EmailOrUserName { get; set; }
        [Required(ErrorMessage = "Please Enter Your Passsword")]
        [DataType(DataType.Password)]
        //[StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters long.")]
        public string? Passsword { get; set; }
        public bool Active { get; set; }
        public bool RememberMe { get; set; }
        public bool ShowPassword { get; set; }
        public string? ReturnUrl { get; set; }

    }
    public class ForgotPasswordViewModel
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; }
    }

    public class ResetPasswordViewModel
    {
        [Required]
        public string Token { get; set; }

        [Required(ErrorMessage = "New password is required")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; }

        [Compare("NewPassword", ErrorMessage = "Passwords don't match")]
        public string ConfirmPassword { get; set; }
    }
}
