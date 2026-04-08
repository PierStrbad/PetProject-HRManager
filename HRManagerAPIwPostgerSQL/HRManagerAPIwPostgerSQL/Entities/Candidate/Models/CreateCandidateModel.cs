namespace HRManagerAPIwPostgerSQL.Entities.Candidate.Models
{
    public record CreateCandidateModel
    {
        public int Id { get; set; }
        public string Created_by_account_id { get; set; } = string.Empty;
        public string Firstname { get; set; } = string.Empty;
        public string Lastname { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Date_of_birth { get; set; } = string.Empty;
        public string Occupation { get; set; } = string.Empty;
        public string Candidate_Employment { get; set; } = string.Empty;
        public string Level_of_education { get; set; } = string.Empty;
        public string EducationInstitution { get; set; } = string.Empty; 
        public int Interview_created_by_account_id { get; set; }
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
