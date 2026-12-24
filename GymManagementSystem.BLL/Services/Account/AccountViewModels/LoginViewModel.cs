using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.BLL.Services.Account.AccountViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage ="Email Is Required")]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage = "Passowrd Is Required")]
        public string Password { get; set; } = default!;
        public bool RememberMe { get; set; }
    }
}
