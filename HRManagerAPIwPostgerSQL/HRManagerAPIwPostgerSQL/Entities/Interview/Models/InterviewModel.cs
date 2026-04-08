namespace HRManagerAPIwPostgerSQL.Entities.Interview.Models
{
    public record InterviewModel
    {
        public int Id { get; set; }
        public string Created_by_account_id { get; set; } = string.Empty;
        public string Updated_by_account_id { get; set; } = string.Empty;
        public int Interview_of_candidate_id { get; set; }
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
