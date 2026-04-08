using Npgsql;
using System.Data;
using HRManagerAPIwPostgerSQL.Entities.Account.Interfaces;
using HRManagerAPIwPostgerSQL.Entities.Account.DTOs;
using HRManagerAPIwPostgerSQL.Helpers.CodeGenerator;
using HRManagerAPIwPostgerSQL.Helpers.PasswordHandler;
namespace HRManagerAPIwPostgerSQL.Entities.Account.Services
{
    public class AccountService : IAccountService
    {
        private readonly IConfiguration _configuration;
        private readonly IPasswordControler _passwordControler;
        private readonly string _connectionString;
        private readonly IAuthenticationService _authenticationService;
        private readonly ICodeGenerator _codeGenerator;
        public AccountService(IConfiguration configuration, IPasswordControler passwordControler, IAuthenticationService authenticationService, ICodeGenerator codeGenerator)
        {
            _configuration = configuration;
            _passwordControler = passwordControler;
            _connectionString = _configuration.GetConnectionString("HRManagerAppCon");
            _authenticationService = authenticationService;
            _codeGenerator = codeGenerator;
        }
        public async Task<(string, string)> CreateAccount(string email, int role_level)
        {

            if (CheckIfEmailExists(email)) return ("email_found", "");

            string query = @"
                INSERT INTO accounts (role_id, firstname, lastname, accountname, accountemail, password, accountstatus, accounthaspermission)
                VALUES (@Role_id, @FirstName, @LastName, @AccountName, @AccountEmail, @Password, @AccountStatus, @AccountHasPermission)
                RETURNING id;
            ";

            DataTable table = new DataTable();
            NpgsqlDataReader myReader;
            try
            {
                string userTempID = _codeGenerator.GenerateSecurityCode();
                string generatedPassword = _passwordControler.CreatePassword(email);
                var hashedPassword = _passwordControler.HashPassword(generatedPassword);
                await using (NpgsqlConnection myCon = new NpgsqlConnection(_connectionString))
                {
                    myCon.Open();

                    await using (NpgsqlCommand myCommand = new NpgsqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@Role_id", role_level);
                        myCommand.Parameters.AddWithValue("@FirstName", $"User{userTempID}FirstName");
                        myCommand.Parameters.AddWithValue("@LastName", $"User{userTempID}LastName");
                        myCommand.Parameters.AddWithValue("@AccountName", $"User{userTempID}");
                        myCommand.Parameters.AddWithValue("@AccountEmail", email);
                        myCommand.Parameters.AddWithValue("@Password", hashedPassword.ToString());
                        myCommand.Parameters.AddWithValue("@AccountStatus", "offline");
                        myCommand.Parameters.AddWithValue("@AccountHasPermission", true);

                        myReader = myCommand.ExecuteReader();
                        table.Load(myReader);

                        myReader.Close();
                        myCon.Close();
                    }
                }

                DataRow[] currentRows = table.Select(null, null, DataViewRowState.CurrentRows);
                string accountId = currentRows[0]["id"].ToString()!;

                if (!insertColumnInTokenAndSecurity(accountId))
                {
                    deleteNewAccount(accountId);
                    return ("database_error", "");
                }

                return (generatedPassword, accountId);
            }
            catch
            {
                return ("database_error", "");
            }
        }

        public async Task<bool> ChangePermission(string account_id, bool permissionValue)
        {
            string query = @"
                UPDATE accounts
                SET accounthaspermission = @permissionValue
                WHERE id = @account_id;
            ";

            DataTable table = new DataTable();
            NpgsqlDataReader myReader;
            try
            {
                await using (NpgsqlConnection myCon = new NpgsqlConnection(_connectionString))
                {
                    myCon.Open();
                    await using (NpgsqlCommand myCommand = new NpgsqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@permissionValue", permissionValue);
                        myCommand.Parameters.AddWithValue("@account_id", account_id);
                        myReader = myCommand.ExecuteReader();
                        table.Load(myReader);

                        myReader.Close();
                        myCon.Close();
                    }
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<DataTable> FetchUsers()
        {
            string query = @"
                SELECT 
                    accounts.id AS ""Id"",
                    roles.name AS ""Role"",
                    firstname AS ""FirstName"",
                    lastname AS ""LastName"",
                    accountname AS ""AccountName"",
                    accountEmail AS ""AccountEmail"",
                    accountstatus AS ""AccountStatus"",
                    accounthaspermission AS ""AccountHasPermission""
                FROM accounts
                JOIN roles ON roles.id = accounts.role_id
                WHERE role_id = 3
                ORDER BY accounts.id ASC;
            ";

            DataTable table = new DataTable();
            NpgsqlDataReader myReader;
            try
            {
                await using (NpgsqlConnection myCon = new NpgsqlConnection(_connectionString))
                {
                    myCon.Open();
                    await using (NpgsqlCommand myCommand = new NpgsqlCommand(query, myCon))
                    {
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
                return new DataTable();
            }
        }

        public async Task<DataTable> FetchAllUsersWithRoles()
        {
            string query = @"
                SELECT 
                    accounts.id AS ""Id"",
                    roles.name AS ""Role"",
                    firstname AS ""FirstName"",
                    lastname AS ""LastName"",
                    accountname AS ""AccountName"",
                    accountEmail AS ""AccountEmail"",
                    accountstatus AS ""AccountStatus"",
                    accounthaspermission AS ""AccountHasPermission""
                FROM accounts
                JOIN roles ON roles.id = accounts.role_id
                WHERE role_id = 2 OR role_id = 3
                ORDER BY accounts.id ASC;
            ";

            DataTable table = new DataTable();
            NpgsqlDataReader myReader;
            try
            {
                await using (NpgsqlConnection myCon = new NpgsqlConnection(_connectionString))
                {
                    myCon.Open();
                    await using (NpgsqlCommand myCommand = new NpgsqlCommand(query, myCon))
                    {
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
                return new DataTable();
            }
        }


        public async Task<bool> RemoveAccount(string account_id)
        {
            string query = @" DELETE FROM accounts WHERE id = @account_id;";

            DataTable table = new DataTable();
            NpgsqlDataReader myReader;
            try
            {
                await using(NpgsqlConnection myCon = new NpgsqlConnection(_connectionString))
                {
                    myCon.Open();
                    await using (NpgsqlCommand myCommand = new NpgsqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@account_id", account_id);
                        myReader = myCommand.ExecuteReader();
                        table.Load(myReader);

                        myReader.Close();
                        myCon.Close();

                    }
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<DataTable> GetAccountData(string token) 
        {
            var principal = _authenticationService.GetPrincipalToken(token);
            var tokenDetails = principal.Claims.ToList();
            string accountId = tokenDetails[0].Value;
            string query = @"
                SELECT
                    firstname AS ""FirstName"",
                    lastname AS ""LastName"",
                    accountname AS ""AccountName"",
                    accountEmail AS ""AccountEmail""
                FROM accounts
                WHERE id = @accountId;
            ";

            DataTable table = new DataTable();
            NpgsqlDataReader myReader;
            try
            {
                await using (NpgsqlConnection myCon = new NpgsqlConnection(_connectionString)) 
                {
                    myCon.Open();
                    await using (NpgsqlCommand myCommand = new NpgsqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@accountId", accountId);
                        myReader = myCommand.ExecuteReader();
                        table.Load(myReader);

                        myReader.Close();
                        myCon.Close();
                    }
                }

                if (table.Rows.Count < 1)
                    return null!;

                return table;
            }
            catch
            {
                return null!;
            }
        }
        public async Task<bool> UpdateAccountInfo(string token, AccountModelDTO accountInfo)
        {
            var principal = _authenticationService.GetPrincipalToken(token);
            var tokenDetails = principal.Claims.ToList();
            string accountId = tokenDetails[0].Value;

            if (!string.IsNullOrEmpty(accountInfo.AccountEmail) && CheckIfEmailExists(accountInfo.AccountEmail)) return false;
            if (!string.IsNullOrEmpty(accountInfo.AccountName) && CheckIfUsernameExists(accountInfo.AccountName)) return false;

            string query = @"
                UPDATE accounts
                SET 
                	firstname = CASE WHEN COALESCE(@firstName, '') != '' THEN @firstName ELSE firstname END,
                	lastname = CASE WHEN COALESCE(@lastName, '') != '' THEN @lastName ELSE lastname END,
                	accountname = CASE WHEN COALESCE(@accountName, '') != '' THEN @accountName ELSE accountname END,
                	accountemail = CASE WHEN COALESCE(@accountEmail, '') != '' THEN @accountEmail ELSE accountemail END
                WHERE id = @accountId;
            ";

            DataTable table = new DataTable();
            try
            {
                await using (NpgsqlConnection myCon = new NpgsqlConnection(_connectionString)) 
                {
                    myCon.Open();
                    await using (NpgsqlCommand myCommnad = new NpgsqlCommand(query, myCon))
                    {
                        myCommnad.Parameters.AddWithValue("@firstName", string.IsNullOrEmpty(accountInfo.FirstName) ? "" : accountInfo.FirstName);
                        myCommnad.Parameters.AddWithValue("@lastName", string.IsNullOrEmpty(accountInfo.LastName) ? "" : accountInfo.LastName);
                        myCommnad.Parameters.AddWithValue("@accountName", string.IsNullOrEmpty(accountInfo.AccountName) ? "" :  accountInfo.AccountName);
                        myCommnad.Parameters.AddWithValue("@accountEmail", string.IsNullOrEmpty(accountInfo.AccountEmail) ? "" :  accountInfo.AccountEmail);
                        myCommnad.Parameters.AddWithValue("@accountId", accountId);
                        myCommnad.ExecuteReader();

                        myCon.Close();
                    }
                }

                return true;
            }
            catch
            {
                return false;
            }
        }
        private bool insertColumnInTokenAndSecurity(string account_id)
        {
            string query = @"
                INSERT INTO tokens (account_id, token, refreshtoken, refreshtoken_expirytime)
                VALUES (@AccountId, @TokenValue, @RefreshToken, @NullDate);

                INSERT INTO security (account_id, accountcode, hasauthenticator, first_time_login)
                VALUES (@AccountId, '0', false, true);
            ";

            DataTable table = new DataTable();
            NpgsqlDataReader myReader;
            try
            {
                using (NpgsqlConnection myCon = new NpgsqlConnection(_connectionString))
                {
                    myCon.Open();
                    using (NpgsqlCommand myCommand = new NpgsqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@AccountId", account_id);
                        myCommand.Parameters.AddWithValue("@TokenValue", $"token{account_id}");
                        myCommand.Parameters.AddWithValue("@RefreshToken", $"refreshtoken{account_id}");
                        myCommand.Parameters.AddWithValue("@NullDate", new DateTime(1111, 1, 1, 0, 0, 0));
                        myReader = myCommand.ExecuteReader();
                        table.Load(myReader);

                        myReader.Close();
                        myCon.Close();
                    }
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        public void deleteNewAccount(string account_id)
        {
            string query = @"
                DELETE FROM accounts
                WHERE id = @AccountId
            ";

            DataTable table = new DataTable();
            NpgsqlDataReader myReader;
            try
            {
                using (NpgsqlConnection myCon = new NpgsqlConnection(_connectionString))
                {
                    myCon.Open();
                    using (NpgsqlCommand myCommand = new NpgsqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@AccountId", account_id);
                        myReader = myCommand.ExecuteReader();
                        table.Load(myReader);

                        myReader.Close();
                        myCon.Close();
                    }
                }
                return;
            }
            catch
            {
                throw new Exception();
            }
        }

        private bool CheckIfEmailExists(string accountEmail) 
        {
            string query = @"
                SELECT 
                    accountemail
                FROM accounts
                WHERE accountemail = @accountEmail;
            ";

            DataTable table = new DataTable();
            NpgsqlDataReader myReader;
            using (NpgsqlConnection myCon = new NpgsqlConnection(_connectionString))
            {
                myCon.Open();
                using (NpgsqlCommand myCommand = new NpgsqlCommand(query, myCon))
                {
                    myCommand.Parameters.AddWithValue("@accountEmail", accountEmail);
                    myReader = myCommand.ExecuteReader();
                    table.Load(myReader);

                    myReader.Close();
                    myCon.Close();
                }
            }

            if (table.Rows.Count < 1)
            {
                return false;
            }

            return true;
        }

        private bool CheckIfUsernameExists(string accountName)
        {
            string query = @"
                SELECT 
                    accountname
                FROM accounts
                WHERE accountname = @accountName;
            ";

            DataTable table = new DataTable();
            NpgsqlDataReader myReader;
            using (NpgsqlConnection myCon = new NpgsqlConnection(_connectionString))
            {
                myCon.Open();
                using (NpgsqlCommand myCommand = new NpgsqlCommand(query, myCon))
                {
                    myCommand.Parameters.AddWithValue("@accountName", accountName);
                    myReader = myCommand.ExecuteReader();
                    table.Load(myReader);

                    myReader.Close();
                    myCon.Close();
                }
            }

            if (table.Rows.Count < 1)
            {
                return false;
            }

            return true;
        }

        public async Task<DataTable> FetchSendingMail()
        {
            string query = @"
                SELECT 
                    sender AS ""SendingMail""
                FROM infoemails
                WHERE id = 1
                ORDER BY id ASC;
            ";

            DataTable table = new DataTable();
            NpgsqlDataReader myReader;
            try
            {
                await using (NpgsqlConnection myCon = new NpgsqlConnection(_connectionString))
                {
                    myCon.Open();
                    await using (NpgsqlCommand myCommand = new NpgsqlCommand(query, myCon))
                    {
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
                return new DataTable();
            }
        }

        public async Task<bool> UpdateSendingMail(string email, string password)
        {
            string query = @"UPDATE infoemails
                              SET
                                  username = @email,
                                  password = @password
                              WHERE id = 1;";

            DataTable table = new DataTable();
            NpgsqlDataReader myReader;
            try
            {
                await using (NpgsqlConnection myCon = new NpgsqlConnection(_connectionString))
                {
                    myCon.Open();
                    await using (NpgsqlCommand myCommand = new NpgsqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@password", password);
                        myCommand.Parameters.AddWithValue("@email", email);
                       
                        myReader = myCommand.ExecuteReader();
                        table.Load(myReader);

                        myReader.Close();
                        myCon.Close();
                    }
                }

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
