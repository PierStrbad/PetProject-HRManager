using HRManagerAPIwPostgerSQL.Entities.Account.DTOs;
using HRManagerAPIwPostgerSQL.Entities.Account.Models;
using System.Security.Claims;

namespace HRManagerAPIwPostgerSQL.Entities.Account.Interfaces
{
    public interface IAuthenticationService
    {
        Task<(TokenModelDTO, string, bool)> Authenticaion(AccountModelDTO accountDetails);
        Task<string> LogoutAccount(string accountToken);
        Task<TokenModelDTO> RefreshToken(TokenModelDTO accountToken);
        Task<(bool, bool, bool)> ChangePassword(PasswordChangeModel payload, string token);
        Task<string> RequestCode(string accountEmail);
        Task<string> ResetPassword(PasswordResetModel payload);
        ClaimsPrincipal GetPrincipalToken(string token);
    }
}
