using System.ComponentModel.DataAnnotations;

namespace HRManagerAPIwPostgerSQL.Entities.Account.Models
{
    public record PasswordResetModel
    {
        [Required]
        public string NewPassword { get; set; } = string.Empty;

        [Required]
        public string AccountCode { get; set; } = string.Empty;
    }
}
