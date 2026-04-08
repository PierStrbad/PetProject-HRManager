namespace HRManagerAPIwPostgerSQL.Entities.EmailSender.Model
{
    public record EmailInformation
    {
        public string? UserEmail { get; set; }
        public string? MailSubject { get; set; }
        public string? MailBody { get; set; }
    }
}
