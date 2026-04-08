using HRManagerAPIwPostgerSQL.Entities.Account.Interfaces;
using HRManagerAPIwPostgerSQL.Entities.Interview.DTOS;
using HRManagerAPIwPostgerSQL.Entities.Interview.Interface;
using Microsoft.IdentityModel.Tokens;
using Npgsql;
using System.Data;

namespace HRManagerAPIwPostgerSQL.Entities.Interview.Services
{
    public class InterviewService : IInterviewService
    {
        private readonly IConfiguration _configuration;
        private readonly string _sqlDataSource;
        private readonly IAuthenticationService _authenticationService;

        public InterviewService(IConfiguration configuration, IAuthenticationService authenticationService)
        {
            _configuration = configuration;

            _sqlDataSource = _configuration.GetConnectionString("HRManagerAppCon");
            _authenticationService = authenticationService;
        }

        public async Task<DataTable> GetAllCandidateInterviewService(int candidateID)
        {
            string query = @"SELECT 
                                CONCAT(candidates.firstname, ' ',candidates.lastname) AS ""Candidate"",
                                interviews.id AS ""Id"",
	                            interviews.position AS ""Position_interview"",
	                            interviews.date_of_application AS ""Date_of_application_interview"",
	                            interviews.date_of_interview AS ""Date_of_interview"",
	                            interviews.comment AS ""Comment_interview"",
	                            interviews.interests AS ""Interests_interview"",
	                            interviews.grade AS ""Grade_interview"",
	                            interviews.employment AS ""Employment_interview"",
	                            interviews.date_of_employment AS ""Date_of_employment_interview""
                            FROM candidates
                            JOIN interviews ON interviews.interviw_of_candidate_id = candidates.id
                            WHERE candidates.id = @candidateID
                            ORDER BY interviews.position ASC;";

            DataTable table = new DataTable();
            NpgsqlDataReader myReader;
            try
            {
                await using (NpgsqlConnection myCon = new NpgsqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    await using (NpgsqlCommand myCommand = new NpgsqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@candidateID", candidateID);

                        myReader = myCommand.ExecuteReader();
                        table.Load(myReader);

                        myReader.Close();
                        myCon.Close();
                    }
                }

                return table;
            }
            catch
            {
                return null!;
            }
        }

        public async Task<DataTable> CretaeInterviewService(InterviewModelDTO interview, string token, string email) 
        {
            var principal = _authenticationService.GetPrincipalToken(token);
            var tokenDetails = principal.Claims.ToList();
            string userID = tokenDetails[0].Value;
            int candidateId;

            string query = @"SELECT id
                             FROM candidates
                             WHERE email = @email;";

            DataTable table = new DataTable();
            NpgsqlDataReader myReader;
            try
            {
                await using (NpgsqlConnection myCon = new NpgsqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    await using NpgsqlCommand myCommand = new NpgsqlCommand(query, myCon);
                    myCommand.Parameters.AddWithValue("@email", email);

                    myReader = myCommand.ExecuteReader();
                    table.Load(myReader);

                    myReader.Close();
                    myCon.Close();
                }

                if (table.Rows.Count == 0) { return table; }
                List<string> accountInfo = new();
                DataRow[] currentRows = table.Select(null, null, DataViewRowState.CurrentRows);
                foreach (DataRow row in currentRows)
                {
                    foreach (DataColumn column in table.Columns)
                    {
                        accountInfo.Add(row[column].ToString()!);
                    }
                }

                candidateId = Convert.ToInt32(accountInfo[0]);

                string query1 = @"  INSERT INTO interviews
                                (created_by_account_id, interviw_of_candidate_id, position, date_of_application, date_of_interview, comment, interests, grade, employment, date_of_employment)
                                VALUES 
                                    (@created_by_account_id, @interviw_of_candidate_id, @position, @date_of_application, @date_of_interview, @comment, @interests, @grade, @employment, @date_of_employment)
                                RETURNING id;";

                table = new DataTable();
                await using (NpgsqlConnection myCon = new NpgsqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    await using NpgsqlCommand myCommand = new NpgsqlCommand(query1, myCon);
                    myCommand.Parameters.AddWithValue("@created_by_account_id", userID);
                    myCommand.Parameters.AddWithValue("@interviw_of_candidate_id", candidateId);
                    myCommand.Parameters.AddWithValue("@position", interview.Position);
                    myCommand.Parameters.AddWithValue("@date_of_application", DateOnly.Parse(interview.Date_of_application));
                    myCommand.Parameters.AddWithValue("@date_of_interview", DateOnly.Parse(interview.Date_of_interview));
                    myCommand.Parameters.AddWithValue("@comment", interview.Comment);
                    myCommand.Parameters.AddWithValue("@interests", interview.Interests);
                    myCommand.Parameters.AddWithValue("@grade", interview.Grade);
                    myCommand.Parameters.AddWithValue("@employment", interview.Employment);
                    myCommand.Parameters.AddWithValue("@date_of_employment", string.IsNullOrEmpty(interview.Date_of_employment) ? DBNull.Value : DateOnly.Parse(interview.Date_of_employment));

                    myReader = myCommand.ExecuteReader();
                    table.Load(myReader);

                    myReader.Close();
                    myCon.Close();
                }

                return table;
            }
            catch
            {
                return null!;
            }
        }

        public async Task<DataTable> UpdateInterviewService(int id, string token, InterviewModelDTO interview)
        {
            List<string> accountInfo = new();

            var principal = _authenticationService.GetPrincipalToken(token);
            var tokenDetails = principal.Claims.ToList();
            string userId = tokenDetails[0].Value;

            string query = @"SELECT 
                                CONCAT(candidates.firstname, ' ',candidates.lastname) AS ""Candidate"",
	                            interviews.position AS ""Position_interview"",
	                            interviews.date_of_application AS ""Date_of_application_interview"",
	                            interviews.date_of_interview AS ""Date_of_interview"",
	                            interviews.comment AS ""Comment_interview"",
	                            interviews.interests AS ""Interests_interview"",
	                            interviews.grade AS ""Grade_interview"",
	                            interviews.employment AS ""Employment_interview"",
	                            interviews.date_of_employment AS ""Date_of_employment_interview""
                            FROM candidates
                            JOIN interviews ON interviews.interviw_of_candidate_id = candidates.id
                            WHERE interviews.id = @id;";

            DataTable table = new DataTable();
            NpgsqlDataReader myReader;
            try
            {
                await using (NpgsqlConnection myCon = new NpgsqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    await using NpgsqlCommand myCommand = new NpgsqlCommand(query, myCon);
                    myCommand.Parameters.AddWithValue("@id", id);

                    myReader = myCommand.ExecuteReader();
                    table.Load(myReader);

                    myReader.Close();
                    myCon.Close();
                }

                DataRow[] currentRows = table.Select(null, null, DataViewRowState.CurrentRows);
                foreach (DataRow row in currentRows)
                {
                    foreach (DataColumn column in table.Columns)
                    {
                        accountInfo.Add(row[column].ToString()!);
                    }
                }

                string query1 = @"UPDATE interviews
                              SET
                                  updated_by_account_id = @updated_by_account_id,
                                  position = @position,
                                  date_of_application = @date_of_application,
                                  date_of_interview = @date_of_interview,
                                  comment = @comment,
                                  interests = @interests,
                                  grade = @grade,
                                  employment = @employment,
                                  date_of_employment = @date_of_employment
                              WHERE id = @id;";

                table = new DataTable();
                await using (NpgsqlConnection myCon = new NpgsqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    await using NpgsqlCommand myCommand = new NpgsqlCommand(query1, myCon);
                    myCommand.Parameters.AddWithValue("@id", id);
                    myCommand.Parameters.AddWithValue("@updated_by_account_id", userId);
                    myCommand.Parameters.AddWithValue("@position", interview.Position.IsNullOrEmpty() ? accountInfo[1] : interview.Position);
                    myCommand.Parameters.AddWithValue("@date_of_application", interview.Date_of_application.IsNullOrEmpty() ? DateOnly.Parse(accountInfo[2].Split(' ')[0]) : DateOnly.Parse(interview.Date_of_application));
                    myCommand.Parameters.AddWithValue("@date_of_interview", interview.Date_of_interview.IsNullOrEmpty() ? DateOnly.Parse(accountInfo[3].Split(' ')[0]) : DateOnly.Parse(interview.Date_of_interview));
                    myCommand.Parameters.AddWithValue("@comment", interview.Comment.IsNullOrEmpty() ? accountInfo[4] : interview.Comment);
                    myCommand.Parameters.AddWithValue("@interests", interview.Interests.IsNullOrEmpty() ? accountInfo[5] : interview.Interests);
                    myCommand.Parameters.AddWithValue("@grade", interview.Grade.IsNullOrEmpty() ? accountInfo[6] : interview.Grade);
                    myCommand.Parameters.AddWithValue("@employment", interview.Employment.ToString().IsNullOrEmpty() ? Convert.ToBoolean(accountInfo[7]) : interview.Employment);
                    if (!interview.Employment.ToString().IsNullOrEmpty() && interview.Employment == false)
                        myCommand.Parameters.AddWithValue("@date_of_employment", DBNull.Value);
                    else
                        myCommand.Parameters.AddWithValue("@date_of_employment", interview.Date_of_employment.IsNullOrEmpty() ? accountInfo[8].IsNullOrEmpty() ? DBNull.Value : DateOnly.Parse(accountInfo[8].Split(' ')[0]) : DateOnly.Parse(interview.Date_of_employment));

                    myReader = myCommand.ExecuteReader();
                    table.Load(myReader);

                    myReader.Close();
                    myCon.Close();
                }

                return table;
            }
            catch
            {
                return null!;
            }
        }

        public async Task<int> DeleteInterviewService(int interviewId)
        {
            string query = @" DELETE FROM interviews WHERE id = @interviewId;";

            DataTable table = new DataTable();
            NpgsqlDataReader myReader;
            try
            {
                await using (NpgsqlConnection myCon = new NpgsqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    await using (NpgsqlCommand myCommand = new NpgsqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@interviewId", interviewId);
                        myReader = myCommand.ExecuteReader();
                        table.Load(myReader);

                        myReader.Close();
                        myCon.Close();

                    }
                }

                return 0;
            }
            catch
            {
                return 1;
            }
        }
    }
}
