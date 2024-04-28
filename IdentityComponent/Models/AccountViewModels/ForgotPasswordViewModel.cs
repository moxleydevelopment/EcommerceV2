using System.ComponentModel.DataAnnotations;

namespace IdentityComponent.Models.AccountViewModels
{
    public record ForgotPasswordViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; init; }
    }
}
