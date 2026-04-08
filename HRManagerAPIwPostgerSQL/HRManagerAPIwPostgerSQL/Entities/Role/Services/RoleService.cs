using HRManagerAPIwPostgerSQL.Entities.Role.Interface;
using Npgsql;
using System.Data;

namespace HRManagerAPIwPostgerSQL.Entities.Role.Services
{
    public class RoleService : IRoleService
    {
        private readonly IConfiguration _configuration;
        private readonly string _sqlDataSource;

        public RoleService(IConfiguration configuration)
        {
            _configuration = configuration;

            _sqlDataSource = _configuration.GetConnectionString("HRManagerAppCon");
        }

        public async Task<List<string>> GetUserRolesService(string userId)
        {
            string query = @"SELECT name FROM roles 
                            JOIN accounts ON accounts.role_id = roles.id
                            WHERE accounts.id = @userId;";

            DataTable table = new DataTable();
            NpgsqlDataReader myReader;
            try
            {
                await using (NpgsqlConnection myCon = new NpgsqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    await using (NpgsqlCommand myCommand = new NpgsqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@userId", userId);
                        myReader = myCommand.ExecuteReader();
                        table.Load(myReader);

                        myReader.Close();
                        myCon.Close();

                    }
                }

                List<string> roles = new();
                DataRow[] currentRows = table.Select(null, null, DataViewRowState.CurrentRows);
                foreach (DataRow row in currentRows)
                {
                    foreach (DataColumn column in table.Columns)
                    {
                        roles.Add(row[column].ToString()!);
                    }
                }

                return roles;
            }
            catch
            {
                return null!;
            }
        }

    }
}
