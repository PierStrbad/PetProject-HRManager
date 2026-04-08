using HRManagerAPIwPostgerSQL.Entities.Candidate.DTOs;
using HRManagerAPIwPostgerSQL.Entities.Candidate.Interface;
using HRManagerAPIwPostgerSQL.Entities.Candidate.Models;
using HRManagerAPIwPostgerSQL.Entities.Candidate.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace HRManagerAPIwPostgerSQL.Entities.Candidate
{
    [Route("api/[controller]")]
    [ApiController]
    public class CandidateDataController : ControllerBase
    {
        /*
         * This controller will bes used for actions relate to
         * creating, updating and deleting the candidate.
         * It will also handle the storing and sending files associted with a candidate.
         */

        private readonly ICandidateService _candidateService;

        public CandidateDataController(ICandidateService candidateService)
        {
            _candidateService = candidateService;
        }

        // creating candidate without interview
        [Authorize]
        [HttpPost]
        [Route("CreateCandidate")]
        public async Task<ActionResult> CreateCandidate(CreateCandidateInfo response)
        {
            var token = Request.Headers.Authorization[0].Replace("Bearer ", "");
            bool result = await _candidateService.CreateCandidateService(response, token);

            if (!result)
                return BadRequest( new { Message = "Candidate can not be created!" });

            return Ok(new { Message = "Candidate created successfully!" });
        }

        // also delets a interview associated with specific candidate
        [Authorize]
        [HttpDelete]
        public async Task<ActionResult> DeleteCandidate([FromQuery] int id)
        {
            bool result = await _candidateService.DeleteCandidateService(id);

            if (!result)
                return BadRequest(new { Message = "Error while deleting candidate!" });

            return Ok(new { Message = "Candidate deleted successfully!" });
        }

        // serch for candidates by inserted keyword
        //[Authorize]
        [HttpPost]
        [Route("SearchCandidates")]
        public async Task<ActionResult> SearchCandidates([FromBody] SearchInputDTO input, [FromQuery] int pageSize, [FromQuery] int pageNumber)
        {
            // Ako korisnik upise No interviews onda mu izlista sve kandidate bez razgovora
               
            (List<CandidateSearchModel> data, int numOfCandidates) = await _candidateService.SearchCandidatesService(input, pageSize, pageNumber);

            if (data == null && numOfCandidates == -1)
                return Problem();
            else if (data == null && numOfCandidates == 0)
                return BadRequest(new { Message = "There is no matching data." });
            return Ok(new
            {
                Data = data,
                numOfCandidates
            });
        }

        [Authorize]
        [HttpGet]
        [Route("CandidateInfo")]
        public async Task<ActionResult> GetCandidateInfo(int candidateID)
        {
            DataTable response = await _candidateService.CandidateInfoService(candidateID);

            if (response == null)
                return BadRequest(new { Message = "Problem with server. Data is missing!" });

            return Ok(response);
        }

        // updating candidate info
        [Authorize]
        [HttpPut]
        [Route("UpdateCandidate")]
        public async Task<ActionResult> UpdateCandidate(int candidateID, CandidateModelDTO candidate)
        {
            var token = Request.Headers.Authorization[0].Replace("Bearer ", "");
            DataTable response = await _candidateService.UpdateCandidateService(candidateID, token, candidate);

            if (response == null)
                return BadRequest(new { Message = "Error while updating candidate!" });

            return Ok(new { Message = "Candidate updated successfully!!" });
        }
    }
}