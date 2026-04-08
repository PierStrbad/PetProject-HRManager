using HRManagerAPIwPostgerSQL.Entities.Account.DTOs;
using HRManagerAPIwPostgerSQL.Entities.Account.Interfaces;
using HRManagerAPIwPostgerSQL.Entities.Account.Models;
using HRManagerAPIwPostgerSQL.Helpers.CodeGenerator;
using HRManagerAPIwPostgerSQL.Helpers.PasswordHandler;
using Microsoft.IdentityModel.Tokens;
using Npgsql;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace HRManagerAPIwPostgerSQL.Entities.Account.Services
{
    public class JwtTokenService : IAuthenticationService
    {
        private readonly IConfiguration _configuration;
        private readonly IPasswordControler _passwordHasher;
        private readonly string _connectionString;
        private readonly ICodeGenerator _codeGenerator;

        public JwtTokenService(IConfiguration configuration, IPasswordControler passwordHasher, ICodeGenerator codeGenerator)
        {
            _configuration = configuration;
            _passwordHasher = passwordHasher;
            _connectionString = _configuration.GetConnectionString("HRManagerAppCon");
            _codeGenerator = codeGenerator;
        }

        public async Task<(TokenModelDTO, string, bool)> Authenticaion(AccountModelDTO accountDetails)
        {
            /*
             * Get the Id, AccountName, AccountEmail of the user if he exists, if not you get a null or empty value.
             * Use the given Id inside the datatable and create a JWT token for that user and store it inside the database
             * and make the tokens refernce the user id.
             */

            string query = @"
                SELECT a.id AS ""id"",
                       firstname AS ""FirstName"",
                       lastname AS ""LastName"",
                       accountname AS ""AccountName"",
                       accountemail AS ""AccountEmail"",
                       password AS ""Password"",
                       accountstatus AS ""AccountStatus"",
                       accounthaspermission AS ""AccountHasPermission"",
                       r.name AS ""Role"",
                       s.first_time_login AS ""First_time_login""
                FROM accounts as a
                JOIN roles as r ON r.id = a.role_id
                JOIN security as s ON s.account_id = a.id
                WHERE accountname = @AccountName OR accountemail = @AccountEmail;
            ";

            DataTable table = new ();
            NpgsqlDataReader myReader;
            try
            {
                await using NpgsqlConnection myConn = new(_connectionString);
                myConn.Open();

                await using NpgsqlCommand myCommand = new (query, myConn);
                myCommand.Parameters.AddWithValue("@AccountName", accountDetails.AccountName);
                myCommand.Parameters.AddWithValue("@AccountEmail", accountDetails.AccountName);
                myReader = myCommand.ExecuteReader();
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

                if (table.Rows.Count > 0)
                {
                    if (!_passwordHasher.VerifyPassword(accountDetails.Password, accountInfo[5]))
                        return (new TokenModelDTO(), "Incorrect username/password.", false);

                    if (!Convert.ToBoolean(accountInfo[7]))
                        return (new TokenModelDTO(), "This account does not have permission to access this site.", false);

                    if (accountInfo[6] == "online")
                        return (new TokenModelDTO(), "This account is currently in use.", false);

                    if (Convert.ToBoolean(accountInfo[9]))
                    {
                        string query1 = @"
                                        UPDATE security
                                        SET first_time_login = false
                                        WHERE account_id = @account_id;
                                        ";

                        DataTable table1 = new ();;

                        myConn.Open();
                        await using NpgsqlCommand myCommand1 = new (query1, myConn);

                        myCommand1.Parameters.AddWithValue("@account_id", accountInfo[0]);
                        myReader = myCommand1.ExecuteReader();
                        table1.Load(myReader);

                        myReader.Close();
                        myConn.Close();
                    }

                    string accessToken = CreateJwtToken(accountInfo[0], accountInfo[8], accountInfo[3]);
                    var refreshToken = CreateJwtRefreshToken("");
                    if (accessToken != null && await UpdateDatabase(accessToken, refreshToken, accountInfo[0]))
                    {
                        return (
                            new TokenModelDTO
                            {
                                Token = accessToken,
                                RefreshToken = refreshToken
                            },
                            "success",
                            Convert.ToBoolean(accountInfo[9])
                        );
                    }
                    return (new TokenModelDTO(), "database_error", false);
                }
                return (new TokenModelDTO(), "notExist", false);
            }
            catch
            {
                return (new TokenModelDTO(), "database_error", false);
            }
        }

        public async Task<string> LogoutAccount(string accountToken)
        {
            var principal = GetPrincipalToken(accountToken);
            var list = principal.Claims.ToList();

            string logoutQuery = @"
            WITH
            	updated_token AS (
            		UPDATE tokens
            		SET token = null,
            			refreshtoken = null,
            		    refreshtoken_expirytime = '1999-01-01 00:00:00'
            		WHERE account_id = @accountId AND token != 'null'
            		RETURNING '' AS account_result, 'updated_token' AS token_result
            	),
            	updated_account AS (
            		UPDATE accounts
            		SET accountstatus = 'offline'
            		WHERE id = @accountId
            			AND COALESCE((
            				SELECT token
            				FROM tokens
            				WHERE account_id = @accountId
            			), 'no_token') != 'no_token'
            		RETURNING 'updated_account' AS account_result, '' AS token_result
            	),
            	not_found AS (
            		SELECT 'no_account' AS account_result, 'no_token' AS token_result
            		WHERE NOT EXISTS (
            			SELECT 1 FROM accounts
            			WHERE id = @accountId
            		)
            	)
            SELECT account_result, (
            	SELECT token_result
            	FROM updated_token
            ) AS token_result
            FROM updated_account
            UNION ALL
            SELECT *
            FROM not_found;
            ";

            DataTable table = new ();
            NpgsqlDataReader myReader;
            try
            {
                await using (NpgsqlConnection myConn = new (_connectionString))
                {
                    myConn.Open();
                    await using NpgsqlCommand myCommand = new (logoutQuery, myConn);
                    myCommand.Parameters.AddWithValue("@accountId", list[0].Value);
                    myReader = myCommand.ExecuteReader();
                    table.Load(myReader);

                    myReader.Close();
                    myConn.Close();
                }
                if (table.Rows.Count < 1)
                    return "badRequest";

                List<string> DBResponse = new List<string>();
                DataRow[] tableRows = table.Select(null, null, DataViewRowState.CurrentRows);
                foreach (DataRow row in tableRows)
                {
                    foreach (DataColumn column in table.Columns)
                    {
                        DBResponse.Add(row[column].ToString()!);
                    }
                }

                if (DBResponse[0] == "updated_account" && DBResponse[1] == "updated_token")
                    return "success";
                return "notFound";
            }
            catch
            {
                return "problem";
            }
        }

        public async Task<string> RequestCode(string accountEmail) 
        {
            string query = @"
                WITH 
                	updated_row AS (
                  	    UPDATE security
                  	    SET accountcode = @resetCode
                  	    WHERE account_id = (
                    	    SELECT id
		                    FROM accounts
		                    WHERE accountemail = @accountEmail
                            )
                  	    RETURNING 'Updated' AS result
                	),
                	not_found AS (
                  		SELECT 'NoData' AS result
                  		WHERE NOT EXISTS (
                    		SELECT 1 FROM security
                            WHERE account_id = (
                    	        SELECT id
		                        FROM accounts
		                        WHERE accountemail = @accountEmail
                            )
                  		)
                	)
                	SELECT result
                	FROM updated_row
                UNION ALL
                	SELECT result
                	FROM not_found;
            ";

            DataTable table = new ();
            NpgsqlDataReader myReader;

            try
            {
                var resetCode = _codeGenerator.GenerateSecurityCode();
                await using (NpgsqlConnection myConn = new (_connectionString))
                {
                    myConn.Open();

                    await using NpgsqlCommand myCommand = new (query, myConn);
                    myCommand.Parameters.AddWithValue("@resetCode", resetCode.ToString());
                    myCommand.Parameters.AddWithValue("@accountEmail", accountEmail);
                    myReader = myCommand.ExecuteReader();
                    table.Load(myReader);

                    myReader.Close();
                    myConn.Close();
                }
                string returnValue = "";
                DataRow[] currentRows = table.Select(null, null, DataViewRowState.CurrentRows);
                returnValue = currentRows[0][table.Columns[0]].ToString()!;

                if (returnValue == "Updated")
                    return resetCode;

                return returnValue;
            }
            catch { return "Problem"; }
        }

        public async Task<string> ResetPassword(PasswordResetModel payload)
        {
            string checkQuery = @"
                WITH
                	correct_code AS (
                		SELECT accounts.id AS accountId
                		FROM security
                		INNER JOIN accounts ON accounts.id = security.account_id 
                		WHERE security.accountcode = @requestCode
                	),
                	incorrect_code AS (
                		SELECT 'err' AS accountId
                		WHERE NOT EXISTS (
                			SELECT 1 FROM security
                			WHERE accountcode = @requestCode
                		)
                	)
                SELECT accountId
                FROM correct_code
                UNION ALL
                SELECT accountId
                FROM incorrect_code;
            ";

            string patchQuery = @"
                UPDATE accounts
                SET password = @newHashedPassword
                WHERE id = @accountId;

                UPDATE security
                SET accountcode = '0'
                WHERE account_id = @accountId;
            ";

            DataTable table = new ();
            NpgsqlDataReader myReader;
            try
            {
                await using NpgsqlConnection myConn = new(_connectionString);
                myConn.Open();

                await using NpgsqlCommand myCheckCommand = new(checkQuery, myConn);
                myCheckCommand.Parameters.AddWithValue("@requestCode", payload.AccountCode);
                myReader = myCheckCommand.ExecuteReader();
                table.Load(myReader);

                myReader.Close();
                myConn.Close();

                DataRow[] currentRows = table.Select(null, null, DataViewRowState.CurrentRows);
                string accountId = currentRows[0][table.Columns[0]].ToString()!;

                if (accountId == "err")
                {
                    RemovingCodeFromDB(accountId);
                    return "wrongC";
                }

                string passwordCheck = _passwordHasher.CheckPasswordStrength(payload.NewPassword);
                if (!string.IsNullOrEmpty(passwordCheck))
                    return passwordCheck;

                var newHashedPassword = _passwordHasher.HashPassword(payload.NewPassword);

                myConn.Open();
                await using NpgsqlCommand myPatchCommand = new(patchQuery, myConn);
                myPatchCommand.Parameters.AddWithValue("@newHashedPassword", newHashedPassword);
                myPatchCommand.Parameters.AddWithValue("@accountId", accountId);
                myReader = myPatchCommand.ExecuteReader();
                table.Load(myReader);

                myReader.Close();
                myConn.Close();

                return "success";
            }
            catch { return ""; }
        }

        public async Task<(bool, bool, bool)> ChangePassword(PasswordChangeModel payload, string token)
        {
            var principal = GetPrincipalToken(token);
            var tokenDetails = principal.Claims.ToList();

            string fetchQuery = @"
                SELECT password
                FROM accounts
                WHERE id = @accountId;
            ";

            string patchQuery = @"
                UPDATE accounts
                SET password = @newHashedPassword
                WHERE id = @accountId;
            ";

            DataTable table = new ();
            NpgsqlDataReader myReader;
            try
            {
                await using NpgsqlConnection myConn = new(_connectionString);
                myConn.Open();
                
                await using NpgsqlCommand myFetchCommand = new (fetchQuery, myConn);

                myFetchCommand.Parameters.AddWithValue("@accountId", tokenDetails[0].Value);
                myReader = myFetchCommand.ExecuteReader();
                table.Load(myReader);

                myReader.Close();
                myConn.Close();

                string oldHashedPassword = "";
                DataRow[] currentRows = table.Select(null, null, DataViewRowState.CurrentRows);
                oldHashedPassword = currentRows[0][table.Columns[0]].ToString()!;

                if (!_passwordHasher.VerifyPassword(payload.OldPassword, oldHashedPassword))
                    return (false, true, false);

                string passwordCheck = _passwordHasher.CheckPasswordStrength(payload.NewPassword);

                if (!string.IsNullOrEmpty(passwordCheck))
                    return (false, false, true);

                var newHashedPassword = _passwordHasher.HashPassword(payload.NewPassword);

                myConn.Open();
                await using NpgsqlCommand myPatchCommand = new(patchQuery, myConn);

                myPatchCommand.Parameters.AddWithValue("@newHashedPassword", newHashedPassword);
                myPatchCommand.Parameters.AddWithValue("@accountId", tokenDetails[0].Value);
                myReader = myPatchCommand.ExecuteReader();
                table.Load(myReader);

                myReader.Close();
                myConn.Close();

                return (true, false, false);
            }
            catch 
            {
                return (false, false, false);
            }
        }

        private void RemovingCodeFromDB(string accountId)
        {
            string query = @"
                UPDATE security
                SET accountcode = '0'
                WHERE account_id = @accountId
            ";

            using (NpgsqlConnection myConn = new (_connectionString)) 
            {
                myConn.Open();

                using NpgsqlCommand myCommand = new(query, myConn);
                myCommand.Parameters.AddWithValue("@accountId", accountId);
                myCommand.ExecuteReader();

                myConn.Close();
            }
        }
        public async Task<TokenModelDTO> RefreshToken(TokenModelDTO accountToken)
        {
            if (string.IsNullOrEmpty(accountToken.Token) || string.IsNullOrEmpty(accountToken.RefreshToken))
                return null!;

            var newAccessToken = "";
            var newRefreshToken = "";
            var principal = GetPrincipalToken(accountToken.Token);
            var list = principal.Claims.ToList();
            string getTokenQuery = @"
                SELECT *
                FROM tokens
                WHERE account_id = @accountId;
            ";

            DataTable tokenTable = new ();
            NpgsqlDataReader myReader;
            try
            {
                await using NpgsqlConnection myConn = new(_connectionString);
                myConn.Open();

                await using NpgsqlCommand myGetTokenCommand = new(getTokenQuery, myConn);

                myGetTokenCommand.Parameters.AddWithValue("@accountId", list[0].Value);
                myReader = myGetTokenCommand.ExecuteReader();
                tokenTable.Load(myReader);

                myReader.Close();
                myConn.Close();

                List<string> tokenInfo = new List<string>();
                DataRow[] currentRows = tokenTable.Select(null, null, DataViewRowState.CurrentRows);
                foreach (DataRow row in currentRows)
                {
                    foreach (DataColumn column in tokenTable.Columns)
                    {
                        tokenInfo.Add(row[column].ToString()!);
                    }
                }

                if (tokenInfo[2] != accountToken.RefreshToken || DateTime.Parse(tokenInfo[3]) <= DateTime.Now)
                    return null!;

                newAccessToken = CreateJwtToken(list[0].Value, list[1].Value, list[2].Value);
                newRefreshToken = CreateJwtRefreshToken(accountToken.RefreshToken);

                string updateTokenQuery = @"
                    UPDATE tokens
                    SET refreshtoken = @newRefreshToken
                    WHERE account_id = @accountId;
                ";
    
                myConn.Open();

                await using NpgsqlCommand myUpdateTokenCommand = new(updateTokenQuery, myConn);

                myUpdateTokenCommand.Parameters.AddWithValue("@newRefreshToken", newRefreshToken);
                myUpdateTokenCommand.Parameters.AddWithValue("@accountId", list[0].Value);
                myReader = myUpdateTokenCommand.ExecuteReader();
                tokenTable.Load(myReader);

                myReader.Close();
                myConn.Close();

                return new TokenModelDTO
                {
                    Token = newAccessToken,
                    RefreshToken = newRefreshToken
                };
            }
            catch
            {
                return null!;
            }
        }

        private async Task<bool> UpdateDatabase(string accessToken, string refreshToken, string account_id)
        {
            string query = @"
                UPDATE tokens
                SET token = @accessToken,
                    refreshtoken = @refreshToken,
                    refreshtoken_expirytime = @expiryTime
                WHERE account_id = @account_id;

                UPDATE accounts
                SET accountstatus = 'online'
                WHERE id = @account_id;
            ";
            DataTable table = new ();
            NpgsqlDataReader myReader;
            try
            {
                await using (NpgsqlConnection myConn = new (_connectionString))
                {
                    myConn.Open();
                    await using NpgsqlCommand myCommand = new(query, myConn);

                    myCommand.Parameters.AddWithValue("@accessToken", accessToken);
                    myCommand.Parameters.AddWithValue("@refreshToken", refreshToken);
                    myCommand.Parameters.AddWithValue("@expiryTime", DateTime.Now.AddHours(8));
                    myCommand.Parameters.AddWithValue("@account_id", account_id);
                    myReader = myCommand.ExecuteReader();
                    table.Load(myReader);

                    myReader.Close();
                    myConn.Close();
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        private static string CreateJwtToken(string accountId, string accountRole, string accountName)
        {
            try
            {
                var jwtTokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.ASCII.GetBytes("secreteHRManagerKey.............");
                var identity = new ClaimsIdentity(new Claim[] {
                    new Claim(JwtRegisteredClaimNames.Sub, accountId),
                    new Claim(ClaimTypes.Role, accountRole),
                    new Claim(JwtRegisteredClaimNames.UniqueName, accountName)
                });

                var credentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256);

                var tokenDescripter = new SecurityTokenDescriptor
                {
                    Subject = identity,
                    Expires = DateTime.Now.AddMinutes(5),
                    SigningCredentials = credentials
                };
                var token = jwtTokenHandler.CreateToken(tokenDescripter);

                return jwtTokenHandler.WriteToken(token);
            }
            catch {
                return null!;
            }
        }

        private static string CreateJwtRefreshToken(string previousRefreshToken)
        {
            var tokenBytes = RandomNumberGenerator.GetBytes(64);
            var refreshToken = Convert.ToBase64String(tokenBytes);

            if (previousRefreshToken == refreshToken) 
            {
                return CreateJwtRefreshToken(previousRefreshToken);
            }

            return refreshToken;
        }

        public ClaimsPrincipal GetPrincipalToken(string token)
        {
            var key = Encoding.ASCII.GetBytes("secreteHRManagerKey.............");
            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateAudience = false,
                ValidateIssuer = false,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateLifetime = false
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            SecurityToken securityToken;
            var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out securityToken);
            var jwtSecurityToken = securityToken as JwtSecurityToken;

            if (jwtSecurityToken == null || !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
            {
                throw new SecurityTokenException("This is Invalid Token!");
            }
            return principal;
        }
    }
}
