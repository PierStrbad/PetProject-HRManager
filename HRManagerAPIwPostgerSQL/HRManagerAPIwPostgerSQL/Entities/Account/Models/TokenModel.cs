namespace HRManagerAPIwPostgerSQL.Entities.Account.Models
{
    public record TokenModel
    {
        public int Id { get; set; }
        public string Account_id { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public DateTime RefreshToken_ExpiryTime { get; set; }
    }
}
