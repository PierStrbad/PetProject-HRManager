using HRManagerAPIwPostgerSQL.Entities.Interview.DTOS;
using HRManagerAPIwPostgerSQL.Entities.Interview.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace HRManagerAPIwPostgerSQL.Entities.Interview
{
    [Route("api/[controller]")]
    [ApiController]
    public class InterviewController : ControllerBase
    {
        /*
         * This controller will bes used for actions relate to
         * creating, updating and deleting the interview.
         */

        private readonly IInterviewService _interviewService;

        public InterviewController(IInterviewService interviewService)
        {
            _interviewService = interviewService;
        }

        // gets information about all interview for specific candidate
        [Authorize]
        [HttpGet]
        [Route("CandidateInterview")]
        public async Task<ActionResult> GetAllCandidateInterview(int candidateID)
        {
            DataTable response = await _interviewService.GetAllCandidateInterviewService(candidateID);

            if (response == null)
                return BadRequest();

            return Ok(new { Interviews = response });

        }

        // creating a new interview
        [Authorize]
        [HttpPost]
        public async Task<ActionResult> CretaeInterview(InterviewModelDTO interview, [FromQuery] string email)
        {
            var token = Request.Headers.Authorization[0].Replace("Bearer ", "");
            DataTable response = await _interviewService.CretaeInterviewService(interview, token, email);

            if (response == null)
                return BadRequest(new { Message = "Interview can not be created!" });
            else if (response.Rows.Count == 0)
                return NotFound(new { Message = "Candidate not found!" });
            else
                return Ok(new { Message = "Interview create successfully!" });
        }

        // updating interview info
        [Authorize]
        [HttpPut]
        [Route("UpdateInterview")]
         public async Task<ActionResult> UpdateInterview(int id, InterviewModelDTO interviews)
         {
            var token = Request.Headers.Authorization[0].Replace("Bearer ", "");
            DataTable response = await _interviewService.UpdateInterviewService(id, token, interviews);

            if (response == null)
                return BadRequest(new { Message = "Error while updating interview!" });

            return Ok(new { Message = "Interview updated successfully!" });

         }

        // delets specific interview
        [Authorize]
        [HttpDelete]
        public async Task<ActionResult> DeleteInterview([FromQuery] int id)
        {
            int result = await _interviewService.DeleteInterviewService(id);

            if (result == 1)
                return BadRequest(new { Message = "Error while deleting interview!" });

            return Ok(new { Message = "Interview deleted successfully!" });
        }
    }
}
