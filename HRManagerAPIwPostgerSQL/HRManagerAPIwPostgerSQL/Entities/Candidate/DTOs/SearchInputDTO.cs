namespace HRManagerAPIwPostgerSQL.Entities.Candidate.DTOs
{
    public record SearchInputDTO
    {
        public string searchParameter { get; set; } = string.Empty;
        public string searchParameterGrade { get; set; } = string.Empty;
        public string Date_of_application_Start { get; set; } = string.Empty;
        public string Date_of_application_End { get; set; } = string.Empty;
        public string Date_of_interview_Start { get; set; } = string.Empty;
        public string Date_of_interview_End { get; set; } = string.Empty;
    }
}
