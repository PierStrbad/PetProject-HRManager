namespace HRManagerAPIwPostgerSQL.Entities.Account.DTOs
{
    public record SecurityModelDTO
    {
        public int AccountCode { get; set; }
        public bool HasAuthentictor { get; set; }
        public bool First_time_login { get; set; }
    }
}
