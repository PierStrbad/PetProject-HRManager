using HRManagerAPIwPostgerSQL.Entities.Account.DTOs;
using System.Data;

namespace HRManagerAPIwPostgerSQL.Entities.Account.Interfaces
{
    public interface IAccountService
    {
        Task<(string, string)> CreateAccount(string email, int role_level);
        Task<bool> ChangePermission(string account_id, bool permissionValue);
        Task<DataTable> FetchUsers();
        Task<DataTable> FetchAllUsersWithRoles();
        Task<bool> RemoveAccount(string account_id);
        Task<DataTable> GetAccountData(string token);
        Task<bool> UpdateAccountInfo(string token, AccountModelDTO accountInfo);
        Task<DataTable> FetchSendingMail();
        Task<bool> UpdateSendingMail(string email, string password);
        void deleteNewAccount(string account_id);
    }
}
