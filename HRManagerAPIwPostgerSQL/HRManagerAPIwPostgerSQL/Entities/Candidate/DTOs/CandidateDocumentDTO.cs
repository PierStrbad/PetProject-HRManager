namespace HRManagerAPIwPostgerSQL.Entities.Candidate.DTOs
{
    public record CandidateDocumentDTO
    {
        public string Filepath { get; set; } = string.Empty;
        public string DocumentType { get; set; } = string.Empty;
    }
}
