namespace HRManagerAPIwPostgerSQL.Entities.Account.Models
{
    public record AccountModel
    {
        public string Id { get; set; } = string.Empty;
        public int Role_id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string AccountName { get; set; } = string.Empty;
        public string AccountEmail { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string AccountStatus { get; set; } = "offline";
        public bool AccountHasPermission { get; set; } = false;
    }
}
