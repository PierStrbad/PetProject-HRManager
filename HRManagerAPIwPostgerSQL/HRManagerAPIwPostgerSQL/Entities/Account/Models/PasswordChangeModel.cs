using System.ComponentModel.DataAnnotations;

namespace HRManagerAPIwPostgerSQL.Entities.Account.Models
{
    public record PasswordChangeModel
    {
        [Required]
        public string OldPassword { get; set; } = string.Empty;

        [Required]
        public string NewPassword { get; set; } = string.Empty;
    }
}
