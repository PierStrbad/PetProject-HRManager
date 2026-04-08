using HRManagerAPIwPostgerSQL.Entities.Interview.Models;

namespace HRManagerAPIwPostgerSQL.Entities.Candidate.Models
{
    public record CandidateModel
    {
        public int Id { get; set; }
        public string Created_by_account_id { get; set; } = string.Empty;
        public string Updated_by_account_id { get; set; } = string.Empty;
        public string Firstname { get; set; } = string.Empty;
        public string Lastname { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateOnly Date_of_birth { get; set; }
        public string Occupation { get; set; } = string.Empty;
        public string Employment { get; set; } = string.Empty;
        public string Level_of_education { get; set; } = string.Empty;
        public string EducationInstitution { get; set; } = string.Empty;
    }
}
