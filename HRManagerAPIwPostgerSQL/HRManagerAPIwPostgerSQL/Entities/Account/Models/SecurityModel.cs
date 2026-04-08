namespace HRManagerAPIwPostgerSQL.Entities.Account.Models
{
    public record SecurityModel
    {
        public int Id { get; set; }
        public string Account_id { get; set; } = string.Empty;
        public int AccountCode { get; set; }
        public bool HasAuthentictor { get; set; }
        public bool First_time_login { get; set; }
    }
}
