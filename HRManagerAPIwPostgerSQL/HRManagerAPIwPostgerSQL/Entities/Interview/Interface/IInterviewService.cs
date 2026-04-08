using HRManagerAPIwPostgerSQL.Entities.Interview.DTOS;
using System.Data;

namespace HRManagerAPIwPostgerSQL.Entities.Interview.Interface
{
    public interface IInterviewService
    {
        Task<DataTable> GetAllCandidateInterviewService(int candidateID);
        Task<DataTable> CretaeInterviewService(InterviewModelDTO interview, string token, string email);
        Task<DataTable> UpdateInterviewService(int id, string token, InterviewModelDTO interviews);
        Task<int> DeleteInterviewService(int interviewId);
    }
}
