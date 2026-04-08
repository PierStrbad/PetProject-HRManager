namespace HRManagerAPIwPostgerSQL.Entities.Interview.Models
{
    public record InterviewSearchModel
    {
        public int Id { get; set; }
        public string Position { get; set; } = string.Empty;
        public string Date_of_application { get; set; } = string.Empty;
        public string Date_of_interview { get; set; } = string.Empty;
        public string Comment { get; set; } = string.Empty;
        public string Interests { get; set; } = string.Empty;
        public string Grade { get; set; } = string.Empty;
        public bool Employment { get; set; }
        public string Date_of_employment { get; set; } = string.Empty;
    }
}
