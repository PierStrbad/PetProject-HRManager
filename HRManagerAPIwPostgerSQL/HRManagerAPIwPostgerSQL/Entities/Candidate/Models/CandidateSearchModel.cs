using HRManagerAPIwPostgerSQL.Entities.Interview.Models;

namespace HRManagerAPIwPostgerSQL.Entities.Candidate.Models
{
    public record CandidateSearchModel
    {
        public int Id { get; set; }
        public string Firstname { get; set; } = string.Empty;
        public string Lastname { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Date_of_birth { get; set; } = string.Empty;
        public string Occupation { get; set; } = string.Empty;
        public string Employment { get; set; } = string.Empty;
        public string Level_of_education { get; set; } = string.Empty;
        public string EducationInstitution { get; set; } = string.Empty;

        public List<InterviewSearchModel> Interviews { get; set; } = new List<InterviewSearchModel>();
    }
}
