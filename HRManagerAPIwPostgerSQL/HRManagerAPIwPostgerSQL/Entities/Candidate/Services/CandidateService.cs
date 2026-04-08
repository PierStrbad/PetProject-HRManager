using HRManagerAPIwPostgerSQL.Entities.Account.Interfaces;
using HRManagerAPIwPostgerSQL.Entities.Candidate.DTOs;
using HRManagerAPIwPostgerSQL.Entities.Candidate.Interface;
using HRManagerAPIwPostgerSQL.Entities.Candidate.Models;
using HRManagerAPIwPostgerSQL.Entities.Interview.Models;
using Microsoft.IdentityModel.Tokens;
using Npgsql;
using NpgsqlTypes;
using System.Data;

namespace HRManagerAPIwPostgerSQL.Entities.Candidate.Services
{
    public class CandidateService : ICandidateService
    {
        private readonly IConfiguration _configuration;
        private readonly string _sqlDataSource;
        private readonly IAuthenticationService _authenticationService;

        public CandidateService(IConfiguration configuration, IAuthenticationService authenticationService)
        {
            _configuration = configuration;

            _sqlDataSource = _configuration.GetConnectionString("HRManagerAppCon");
            _authenticationService = authenticationService;
        }

        public async Task<bool> CreateCandidateService(CreateCandidateInfo candidateInfo, string token)
        {
            var principal = _authenticationService.GetPrincipalToken(token);
            var tokenDetails = principal.Claims.ToList();
            string userId = tokenDetails[0].Value;

            string queryCandidate = @"
                INSERT INTO candidates 
                 (created_by_account_id, firstname, lastname, email, date_of_birth, occupation, employment, level_of_education, educationinstitution)
                VALUES
                 (@created_by_account_id, @firstname, @lastname, @email, @date_of_birth, @occupation, @employment, @level_of_education, @educationinstitution);

                SELECT id
                FROM candidates
                WHERE email = @email;
            ";

            DataTable table = new ();
            NpgsqlDataReader myReader;
            try
            {
                await using (NpgsqlConnection myConn = new (_sqlDataSource))
                {
                    myConn.Open();

                    await using NpgsqlCommand myCommand = new(queryCandidate, myConn);

                    // parameters for adding candidate
                    myCommand.Parameters.AddWithValue("@created_by_account_id", userId);
                    myCommand.Parameters.AddWithValue("@firstname", candidateInfo.Candidate!.Firstname);
                    myCommand.Parameters.AddWithValue("@lastname", candidateInfo.Candidate.Lastname);
                    myCommand.Parameters.AddWithValue("@email", candidateInfo.Candidate.Email);
                    myCommand.Parameters.AddWithValue("@date_of_birth", DateOnly.Parse(candidateInfo.Candidate.Date_of_birth));
                    myCommand.Parameters.AddWithValue("@occupation", candidateInfo.Candidate.Occupation);
                    myCommand.Parameters.AddWithValue("@employment", candidateInfo.Candidate.Employment);
                    myCommand.Parameters.AddWithValue("@level_of_education", candidateInfo.Candidate.Level_of_education);
                    myCommand.Parameters.AddWithValue("@educationinstitution", candidateInfo.Candidate.EducationInstitution);

                    myReader = myCommand.ExecuteReader();
                    table.Load(myReader);

                    myReader.Close();
                    myConn.Close();
                }

                List<string> accountInfo = new();
                DataRow[] currentRows = table.Select(null, null, DataViewRowState.CurrentRows);
                foreach (DataRow row in currentRows)
                {
                    foreach (DataColumn column in table.Columns)
                    {
                        accountInfo.Add(row[column].ToString()!);
                    }
                }

                int candidateId = Convert.ToInt32(accountInfo[0]);

                foreach (string filetype in candidateInfo.Filetypes!)
                {

                    bool result = await InsertDocument(candidateId, new CandidateDocumentDTO
                    {
                        Filepath = candidateInfo.Folderpath!,
                        DocumentType = filetype
                    });

                    if (!result)
                        return false!;
                }

                return true;
            }
            catch { return false; }
        }

        public async Task<(List<CandidateSearchModel>, int)> SearchCandidatesService(SearchInputDTO input, int pageSize, int pageNumber)
        {
            DataTable dataTable = new();
            NpgsqlDataReader myReader;
            pageNumber = (pageNumber - 1) * pageSize;

            string getCandidatesQuery = @"
                SELECT
	                COUNT(*) OVER (),
	                *
                FROM
	                CANDIDATES
                WHERE
	                (
	 	                COALESCE(@firstname, '') = '' -- firstname
	 	                AND COALESCE(@lastname, '') = ''  -- lastname
	 	                AND COALESCE(@email, '') = ''  -- email
	 	                AND COALESCE(@occupation, '') = ''  -- occupation
	 	                AND COALESCE(@emplyoment, '') = ''  -- employment
	 	                AND COALESCE(@level_of_education, '') = ''  -- level_of_education
	 	                AND COALESCE(@position, '') = ''  -- position
	 	                AND COALESCE(@grade, '') = ''  -- grade
	 	                AND COALESCE(@interests, '') = ''  -- interests
	 	                AND COALESCE(@date_of_application_start, '1970-01-01') = '1970-01-01'  -- start date of application
	 	                AND COALESCE(@date_of_application_end, '1970-01-01') = '1970-01-01'  -- end date of application
		                AND COALESCE(@date_of_interview_start, '1970-01-01') = '1970-01-01'  -- start date of interview
	 	                AND COALESCE(@date_of_interview_end, '1970-01-01') = '1970-01-01'  -- end date of interview
	                )
	                OR
	                (
		                (COALESCE(@firstname, '') != '' AND firstname ~~* (@firstname || '%'))
		                OR (COALESCE(@lastname, '') != '' AND lastname ~~* @lastname)
		                OR (COALESCE(@email, '') != '' AND email ~~* @email)
		                OR (COALESCE(@occupation, '') != '' AND occupation ~~* (@occupation || '%'))
		                OR (COALESCE(@emplyoment, '') != '' AND employment ~~* @emplyoment)
		                OR (COALESCE(@level_of_education, '') != '' AND level_of_education ~~* (@level_of_education || '%'))
	                )
	                OR 
	                EXISTS (
		                SELECT
			                *
		                FROM
			                INTERVIEWS
		                WHERE
			                INTERVIW_OF_CANDIDATE_ID = CANDIDATES.ID
			                AND (
				                (COALESCE(@position, '') != '' AND POSITION ~~* @position)
				                OR
                                (
                                   (
		                               COALESCE(@date_of_application_start, NULL) IS NOT NULL
		                               AND COALESCE(@date_of_application_end, NULL) IS NOT NULL
		                               AND DATE_OF_APPLICATION BETWEEN @date_of_application_start AND @date_of_application_end
	                               )
	                               OR (
		                               COALESCE(@date_of_application_start, NULL) IS NOT NULL
		                               AND COALESCE(@date_of_application_end, NULL) IS NULL
		                               AND @date_of_application_start <= DATE_OF_APPLICATION
	                               )
	                               OR (
		                               COALESCE(@date_of_application_start, NULL) IS NULL
		                               AND COALESCE(@date_of_application_end, NULL) IS NOT NULL
		                               AND DATE_OF_APPLICATION <= @date_of_application_end
	                               ) 
                                )
				                OR (COALESCE(@grade, '') != '' AND GRADE ~~* @grade)
				                OR (COALESCE(@interests, '') != '' AND INTERESTS ~~* (@interests || '%'))
OR
                                (
                                   (
		                               COALESCE(@date_of_interview_start, NULL) IS NOT NULL
		                               AND COALESCE(@date_of_interview_end, NULL) IS NOT NULL
		                               AND DATE_OF_INTERVIEW BETWEEN @date_of_interview_start AND @date_of_interview_end
	                               )
	                               OR (
		                               COALESCE(@date_of_interview_start, NULL) IS NOT NULL
		                               AND COALESCE(@date_of_interview_end, NULL) IS NULL
		                               AND @date_of_interview_start <= DATE_OF_INTERVIEW
	                               )
	                               OR (
		                               COALESCE(@date_of_interview_start, NULL) IS NULL
		                               AND COALESCE(@date_of_interview_end, NULL) IS NOT NULL
		                               AND DATE_OF_INTERVIEW <= @date_of_interview_end
	                               ) 
                                )
			                )
	                )
                ORDER BY
	                CANDIDATES.ID
                LIMIT
	                @pageSize
                OFFSET
	                @pageNumber;
            ";


            string getInterviewsQuery = @"
                SELECT *
                FROM interviews
                WHERE interviw_of_candidate_id = ANY(@candidates)
                ORDER BY interviw_of_candidate_id;
            ";

            dynamic parameterValue = input.searchParameter.IsNullOrEmpty() ? DBNull.Value : input.searchParameter;

            try
            {
                DataRow[] candidateRows = null!;
                DataRow[] interviewRows = null!;
                List<int> listOfIds = new();
                int numOfCandidates = 0;
                await using (NpgsqlConnection myConn = new(_sqlDataSource))
                {
                    myConn.Open();
                    await using NpgsqlCommand myCandidateCommand = new(getCandidatesQuery, myConn);
                    myCandidateCommand.Parameters.AddWithValue("@firstname", parameterValue);
                    myCandidateCommand.Parameters.AddWithValue("@lastname", parameterValue);
                    myCandidateCommand.Parameters.AddWithValue("@email", parameterValue);
                    myCandidateCommand.Parameters.AddWithValue("@occupation", parameterValue);
                    myCandidateCommand.Parameters.AddWithValue("@emplyoment", parameterValue);
                    myCandidateCommand.Parameters.AddWithValue("@level_of_education", parameterValue);
                    myCandidateCommand.Parameters.AddWithValue("@position", parameterValue);

                    var startAppDateParam = new NpgsqlParameter("@date_of_application_start", NpgsqlDbType.Date)
                    {
                        Value = string.IsNullOrEmpty(input.Date_of_application_Start) ? DBNull.Value : DateOnly.Parse(input.Date_of_application_Start)
                    };
                    myCandidateCommand.Parameters.Add(startAppDateParam);

                    var endAppDateParam = new NpgsqlParameter("@date_of_application_end", NpgsqlDbType.Date)
                    {
                        Value = string.IsNullOrEmpty(input.Date_of_application_End) ? DBNull.Value : DateOnly.Parse(input.Date_of_application_End)
                    };
                    myCandidateCommand.Parameters.Add(endAppDateParam);

                    var startIntDateParam = new NpgsqlParameter("@date_of_interview_start", NpgsqlDbType.Date)
                    {
                        Value = string.IsNullOrEmpty(input.Date_of_interview_Start) ? DBNull.Value : DateOnly.Parse(input.Date_of_interview_Start)
                    };
                    myCandidateCommand.Parameters.Add(startIntDateParam);

                    var endIntDateParam = new NpgsqlParameter("@date_of_interview_end", NpgsqlDbType.Date)
                    {
                        Value = string.IsNullOrEmpty(input.Date_of_interview_End) ? DBNull.Value : DateOnly.Parse(input.Date_of_interview_End)
                    };
                    myCandidateCommand.Parameters.Add(endIntDateParam);

                    myCandidateCommand.Parameters.AddWithValue("@grade", input.searchParameterGrade.IsNullOrEmpty() ? DBNull.Value : input.searchParameterGrade);
                    myCandidateCommand.Parameters.AddWithValue("@interests", parameterValue);
                    myCandidateCommand.Parameters.AddWithValue("@pageSize", pageSize);
                    myCandidateCommand.Parameters.AddWithValue("@pageNumber", pageNumber);
                    myReader = myCandidateCommand.ExecuteReader();
                    dataTable.Load(myReader);
                    myReader.Close();
                    myConn.Close();

                    if (dataTable.Rows.Count == 0)
                        return (null!, 0);

                    numOfCandidates = Convert.ToInt32(dataTable.Select(null, null, DataViewRowState.CurrentRows)[0]["count"].ToString()!);
                    candidateRows = dataTable.Select(null, null, DataViewRowState.CurrentRows);

                    foreach (var candidateRow in candidateRows) { 
                        listOfIds.Add(Convert.ToInt32(candidateRow["id"].ToString()!));
                    
                    }

                    dataTable = new();
                    myConn.Open();

                    await using NpgsqlCommand myInterviewCommand = new(getInterviewsQuery, myConn);

                    myInterviewCommand.Parameters.AddWithValue("@candidates", listOfIds.ToArray());
                    myReader = myInterviewCommand.ExecuteReader();
                    dataTable.Load(myReader);

                    myReader.Close();
                    myConn.Close();

                    interviewRows = dataTable.Select(null, null, DataViewRowState.CurrentRows);
                }

                return (CreateCorrectReturnType(candidateRows, interviewRows, listOfIds), numOfCandidates);
            }
            catch { return (null!, -1); }
        }

        private static List<CandidateSearchModel> CreateCorrectReturnType(DataRow[] candidateRows, DataRow[] interviewRows, List<int> listOfIds)
        {
            try
            {
                List<CandidateSearchModel> data = new();
                InterviewSearchModel nullInterview = new()
                {
                    Id = 0,
                    Position = "N/A",
                    Date_of_application = "N/A",
                    Date_of_interview = "N/A",
                    Comment = "N/A",
                    Interests = "N/A",
                    Grade = "N/A",
                    Employment = false,
                    Date_of_employment = "N/A"
                };
                int index = 0;
                for (int i = 0; i < listOfIds.Count; i++)
                {
                    List<InterviewSearchModel> interviews = new();
                    data.Add(new CandidateSearchModel
                    {
                        Id = Convert.ToInt32(candidateRows[i]["id"].ToString()!),
                        Firstname = candidateRows[i]["firstname"].ToString()!,
                        Lastname = candidateRows[i]["lastname"].ToString()!,
                        Email = candidateRows[i]["email"].ToString()!,
                        Date_of_birth = candidateRows[i]["date_of_birth"].ToString()!,
                        Occupation = candidateRows[i]["occupation"].ToString()!,
                        Employment = candidateRows[i]["employment"].ToString()!,
                        Level_of_education = candidateRows[i]["level_of_education"].ToString()!,
                        EducationInstitution = candidateRows[i]["educationinstitution"].ToString()!,
                        Interviews = new List<InterviewSearchModel>()
                    });
                    if (interviewRows.Length > 0)
                    {
                        while (listOfIds[i] == Convert.ToInt16(interviewRows[index]["interviw_of_candidate_id"].ToString()!))
                        {
                            interviews.Add(new InterviewSearchModel
                            {
                                Id = Convert.ToInt16(interviewRows[index]["id"].ToString()!),
                                Position = interviewRows[index]["position"].ToString()!,
                                Date_of_application = interviewRows[index]["date_of_application"].ToString()!,
                                Date_of_interview = interviewRows[index]["date_of_interview"].ToString()!,
                                Comment = interviewRows[index]["comment"].ToString()!,
                                Interests = interviewRows[index]["interests"].ToString()!,
                                Grade = interviewRows[index]["grade"].ToString()!,
                                Employment = Convert.ToBoolean(interviewRows[index]["employment"].ToString()!),
                                Date_of_employment = interviewRows[index]["date_of_employment"] == DBNull.Value ? "N/A" : interviewRows[index]["date_of_employment"].ToString()!
                            });
                            if (index < interviewRows.Length - 1)
                                index += 1;
                            else break;
                        }
                        data[i].Interviews = interviews;
                        if (data[i].Interviews.Count == 0) data[i].Interviews.Add(nullInterview);
                    }
                    else {
                        data[i].Interviews.Add(nullInterview);
                    } 
                }
                return data;
            }
            catch { return null!; }
        }

        // It also deletes the interview and file path associated with the candidate
        public async Task<bool> DeleteCandidateService(int candidateId)
        {
            string filepath = "";
            string fetchQuery = @" 
                SELECT filepath 
                FROM candidatedocuments
                WHERE candidate_id = @candidateId;
            ";

            string deleteQuery = @" DELETE FROM candidates WHERE id = @candidateid;";

            DataTable table = new ();
            NpgsqlDataReader myReader;
            try
            {
                await using NpgsqlConnection myConn = new(_sqlDataSource);
                myConn.Open();

                await using NpgsqlCommand myFetchCommand = new(fetchQuery, myConn);

                myFetchCommand.Parameters.AddWithValue("@candidateid", candidateId);
                myReader = myFetchCommand.ExecuteReader();
                table.Load(myReader);

                myReader.Close();
                myConn.Close();

                List<string> accountInfo = new();
                DataRow[] currentRows = table.Select(null, null, DataViewRowState.CurrentRows);
                foreach (DataRow row in currentRows)
                {
                    foreach (DataColumn column in table.Columns)
                    {
                        accountInfo.Add(row[column].ToString()!);
                    }
                }

                if (accountInfo.Count != 0)
                    filepath = accountInfo[0];

                if (filepath != "")
                    File.Delete(filepath!);

                myConn.Open();
                await using NpgsqlCommand myDeleteCommand = new(deleteQuery, myConn);

                myDeleteCommand.Parameters.AddWithValue("@candidateid", candidateId);
                myReader = myDeleteCommand.ExecuteReader();

                myReader.Close();
                myConn.Close();

                return true;
            }
            catch { return false; }
        }

        public async Task<DataTable> CandidateInfoService(int candidateID)
        {
            string query = @"SELECT 
                                 candidates.id AS ""Id"",
                                 candidates.firstname AS ""FirstName"",
                                 candidates.lastname AS ""LastName"",
	                             candidates.email AS ""Email"",
                                 candidates.date_of_birth AS ""Date_of_birth"",
                                 candidates.occupation AS ""Occupation"",
                                 candidates.employment AS ""Employment"",
                                 candidates.level_of_education AS ""Level_of_education"",
                                 candidates.educationinstitution AS ""Educationinstitution"",
                                 CONCAT(accounts.firstname, ' ', accounts.lastname) AS ""Created_by""
                            FROM candidates
                            JOIN accounts ON accounts.id = candidates.created_by_account_id
                            WHERE candidates.id = @candidateID;";

            DataTable table = new ();
            NpgsqlDataReader myReader;
            try
            {
                await using (NpgsqlConnection myConn = new (_sqlDataSource))
                {
                    myConn.Open();
                    await using NpgsqlCommand myCommand = new(query, myConn);
                    myCommand.Parameters.AddWithValue("@candidateID", candidateID);

                    myReader = myCommand.ExecuteReader();
                    table.Load(myReader);

                    myReader.Close();
                    myConn.Close();
                }

                return table;
            }
            catch { return null!; }
        }

        public async Task<DataTable> UpdateCandidateService(int candidateID, string token, CandidateModelDTO candidate)
        {
            List<string> accountInfo = new();

            var principal = _authenticationService.GetPrincipalToken(token);
            var tokenDetails = principal.Claims.ToList();
            string userId = tokenDetails[0].Value;

            DataTable table = new();
            NpgsqlDataReader myReader;
            try
            {
                await using (NpgsqlConnection myCon = new (_sqlDataSource))
                {
                    myCon.Open();
                    await using NpgsqlCommand myCommand = new(
                        @"SELECT 
                            candidates.id,
	                        candidates.firstname,
                            candidates.lastname,
	                        candidates.email,
                            candidates.date_of_birth,
                            candidates.occupation,
                            candidates.employment,
                            candidates.level_of_education,
                            candidates.educationinstitution
                          FROM candidates
                          WHERE id = @candidateID;"
                        , myCon);

                    myCommand.Parameters.AddWithValue("@candidateID", candidateID);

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

                table = new();
                await using (NpgsqlConnection myCon = new (_sqlDataSource))
                {
                    myCon.Open();
                    await using NpgsqlCommand myCommand = new(
                        @"UPDATE candidates
                              SET
                                  updated_by_account_id = @updated_by_account_id,
                                  firstname = @firstname,
                                  lastname = @lastname,
                                  email = @email,
                                  date_of_birth = @date_of_birth,
                                  occupation = @occupation,
                                  employment = @employment,
                                  level_of_education = @level_of_education,
                                  educationinstitution = @educationinstitution
                              WHERE id = @candID;"
                        , myCon);

                    myCommand.Parameters.AddWithValue("@candID", candidateID);
                    myCommand.Parameters.AddWithValue("@updated_by_account_id", userId);
                    myCommand.Parameters.AddWithValue("@firstname", candidate.Firstname.IsNullOrEmpty() ? accountInfo[1] : candidate.Firstname);
                    myCommand.Parameters.AddWithValue("@lastname", candidate.Lastname.IsNullOrEmpty() ? accountInfo[2] : candidate.Lastname);
                    myCommand.Parameters.AddWithValue("@email", candidate.Email.IsNullOrEmpty() ? accountInfo[3] : candidate.Email);
                    myCommand.Parameters.AddWithValue("@date_of_birth", candidate.Date_of_birth.IsNullOrEmpty() ? DateOnly.Parse(accountInfo[4].Split(' ')[0]) : DateOnly.Parse(candidate.Date_of_birth));
                    myCommand.Parameters.AddWithValue("@occupation", candidate.Occupation.IsNullOrEmpty() ? accountInfo[5] : candidate.Occupation);
                    myCommand.Parameters.AddWithValue("@employment", candidate.Employment.IsNullOrEmpty() ? accountInfo[6] : candidate.Employment);
                    myCommand.Parameters.AddWithValue("@level_of_education", candidate.Level_of_education.IsNullOrEmpty() ? accountInfo[7] : candidate.Level_of_education);
                    myCommand.Parameters.AddWithValue("@educationinstitution", candidate.EducationInstitution.IsNullOrEmpty() ? accountInfo[8] : candidate.EducationInstitution);

                    myReader = myCommand.ExecuteReader();
                    table.Load(myReader);

                    myReader.Close();
                    myCon.Close();
                }
                return table;
            }
            catch { return null!; }
        }

        public async Task<bool> InsertDocument(int candidateId, CandidateDocumentDTO documentInfo)
        {
            string query = @"
                INSERT INTO candidatedocuments (candidate_id, filepath, documenttype)
                VALUES
                (@candidate_id, @filepath, @documenttype);
            ";

            DataTable table = new DataTable();
            NpgsqlDataReader myReader;
            try
            {
                await using (NpgsqlConnection myConn = new(_sqlDataSource))
                {
                    myConn.Open();
                    await using NpgsqlCommand myCommand = new(query, myConn);
                    myCommand.Parameters.AddWithValue("@candidate_id", candidateId);
                    myCommand.Parameters.AddWithValue("@filepath", documentInfo.Filepath);
                    myCommand.Parameters.AddWithValue("@documenttype", documentInfo.DocumentType);
                    myReader = myCommand.ExecuteReader();
                    table.Load(myReader);

                    myReader.Close();
                    myConn.Close();
                }
                return true;
            }
            catch { return false; }
        }

        public async Task<string> GetCandidateFolder(int candidateId)
        {
            string query = @"
                            SELECT DISTINCT candidatedocuments.filepath 
                            FROM candidatedocuments
                            JOIN candidates ON candidates.id = candidatedocuments.candidate_id
                            WHERE candidates.id = @candidate_id;
            ";

            DataTable table = new ();
            NpgsqlDataReader myReader;
            try
            {
                await using (NpgsqlConnection myConn = new NpgsqlConnection(_sqlDataSource))
                {
                    myConn.Open();
                    await using NpgsqlCommand myCommand = new(query, myConn);
                    myCommand.Parameters.AddWithValue("@candidate_id", candidateId);
                    myReader = myCommand.ExecuteReader();
                    table.Load(myReader);

                    myReader.Close();
                    myConn.Close();
                }

                List<string> accountInfo = new();
                DataRow[] currentRows = table.Select(null, null, DataViewRowState.CurrentRows);
                foreach (DataRow row in currentRows)
                {
                    foreach (DataColumn column in table.Columns)
                    {
                        accountInfo.Add(row[column].ToString()!);
                    }
                }

                return accountInfo[0];
            }
            catch
            {
                return "Path does not exist!";
            }
        }
    }

    public record CreateCandidateInfo
    {
        public CandidateModelDTO? Candidate { get; set; }
        public string[]? Filetypes { get; set; }
        public string? Folderpath { get; set; }
    }
}