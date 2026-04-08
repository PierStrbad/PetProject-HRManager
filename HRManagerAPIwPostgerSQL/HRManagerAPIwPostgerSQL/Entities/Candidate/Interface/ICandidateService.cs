using HRManagerAPIwPostgerSQL.Entities.Candidate.DTOs;
using HRManagerAPIwPostgerSQL.Entities.Candidate.Models;
using HRManagerAPIwPostgerSQL.Entities.Candidate.Services;
using System.Data;

namespace HRManagerAPIwPostgerSQL.Entities.Candidate.Interface
{
    public interface ICandidateService
    {
        Task<bool> CreateCandidateService(CreateCandidateInfo candidate, string token);
        Task<bool> DeleteCandidateService(int candidateId);
        Task<(List<CandidateSearchModel>, int)> SearchCandidatesService(SearchInputDTO input, int pageSize, int pageNumber);
        Task<DataTable> CandidateInfoService(int candidateID);
        Task<DataTable> UpdateCandidateService(int candidateID, string token, CandidateModelDTO candidate);
        Task<bool> InsertDocument(int candidateId, CandidateDocumentDTO documentInfo);
        Task<string> GetCandidateFolder(int candidateId);
    }
}