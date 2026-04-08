using System.ComponentModel.DataAnnotations;

namespace HRManagerAPIwPostgerSQL.Entities.Account.DTOs
{
    public record TokenModelDTO
    {
        [Required]
        public string Token { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
    }
}
