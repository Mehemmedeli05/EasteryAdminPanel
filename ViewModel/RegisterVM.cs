using System.ComponentModel.DataAnnotations;

namespace EasteryAdminPanel.ViewModel
{
    public class RegisterVM
    {
        [Required]
        public string FullName { get; set; }
        [Required]
        public string Username { get; set; }
        [Required,DataType(DataType.EmailAddress)]
        public string Email { get; set; }
        [Required,DataType(DataType.Password)]
        public string Password { get; set; }
        [Required,DataType(DataType.Password),Compare(nameof(Password),ErrorMessage ="Your password does't macth.")]
        public string ConfirmPassword { get; set; }

    }
}
