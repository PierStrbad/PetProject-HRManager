using Microsoft.AspNetCore.Mvc;
using System.Data;
using Microsoft.AspNetCore.Authorization;
using System.ComponentModel.DataAnnotations;
using HRManagerAPIwPostgerSQL.Entities.Account.Interfaces;
using HRManagerAPIwPostgerSQL.Entities.Account.DTOs;
using HRManagerAPIwPostgerSQL.Entities.EmailSender.Model;
using HRManagerAPIwPostgerSQL.Entities.EmailSender.Interface;
using HRManagerAPIwPostgerSQL.Entities.Account.Models;

namespace HRManagerAPIwPostgerSQL.Entities.Account
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IEmailService _emailService;
        private readonly IAuthenticationService _authenticationService;
        private readonly IAccountService _accountService;
        public AccountController(IEmailService emailService, IAuthenticationService authenticationService,
            IAccountService accountService)
        {
            _emailService = emailService;
            _authenticationService = authenticationService;
            _accountService = accountService;
        }

        [HttpPost]
        [Route("AuthenticateAccount")]
        public async Task<ActionResult> AuthenticateAccount([FromBody] AccountModelDTO accountDetails)
        {
            var (tokenData, problemDescription, firstTimeLogin) = await _authenticationService.Authenticaion(accountDetails);

            if (problemDescription == "success")
            {
                return Ok(
                    new
                    {
                        TokenData = tokenData,
                        FirstTimeLogin = firstTimeLogin
                    }
                );
            }
            else if (problemDescription == "First time login")
            {
                return Ok(
                    new
                    {
                        TokenData = tokenData,
                        FirstTimeLogin = true
                    }
                );
            }
            else if (problemDescription == "database_error")
                return Problem();
            else if (problemDescription == "notExist") 
            {
                return NotFound(new { Message = "This account does not exist." });
            }
            else
                return BadRequest(new { Message = problemDescription });
        }

        [Authorize(Policy = "superadmin, admin")]
        [HttpPost]
        [Route("create-user")]
        public async Task<ActionResult> CreateUser([FromQuery] string email, [FromQuery] int role_level)
        {
            if (role_level <= 1 || role_level > 3)
                return BadRequest();

            var (returnValue, accountID) = await _accountService.CreateAccount(email, role_level);
            switch (returnValue)
            {
                case "email_found":
                    return BadRequest(new { Message = "Email is already in use" });
                case "database_error":
                    return Problem();
                default:
                    EmailInformation recieverInfo = new EmailInformation
                    {
                        UserEmail = email,
                        MailSubject = "Your account details",
                        MailBody = returnValue
                    };
                    var message = new Message(new string[] { recieverInfo.UserEmail! }, recieverInfo.MailSubject!, recieverInfo.MailBody!);
                    if (_emailService.SendEmail(message))
                    {
                        return Ok(new { Message = "Created new Account" });
                    }

                    _accountService.deleteNewAccount(accountID);
                    return Problem();
            }
        }

        [HttpPatch]
        [Route("LogoutAccount")]
        // It only requires the token, it does not require the refresh token
        public async Task<ActionResult> LogoutAccount()
        {
            var token = Request.Headers.Authorization[0].Replace("Bearer ", "");
            string response = await _authenticationService.LogoutAccount(token);
            if (response == "success")
                return Ok();
            else if (response == "notFound")
                return NotFound(new { Message = "Account does not exist" });
            else if (response == "badRequest")
                return BadRequest(new { Message = "Token is not assigned to user" });
            return Problem("Unsuccessfull logout.");
        }

        [Authorize(Policy = "superadmin, admin")]
        [HttpDelete]
        public async Task<ActionResult> RemoveAccount([FromQuery]string account_id)
        {
            if (!await _accountService.RemoveAccount(account_id))
                return Problem();
            return Ok(new { Message = "Successfully removed the account." });
        }

        // Implement setting the token values inside the local storage of Swagger to test this --> ADDED
        [Authorize(Policy = "superadmin, admin")]
        [HttpGet]
        [Route("GetUsers")]
        public async Task<ActionResult> GetAllUsers()
        {
            DataTable table = await _accountService.FetchUsers();

            if (table.Rows.Count > 0)
                return Ok(new { Users = table });
            return Problem();
        }

        [Authorize(Policy = "superadmin")]
        [HttpGet]
        [Route("GetAllUsersWithRole")]
        public async Task<ActionResult> GetAllUsersWithRole()
        {
            DataTable table = await _accountService.FetchAllUsersWithRoles();

            if (table.Rows.Count > 0)
                return Ok(new { Users = table });
            return Problem();
        }

        [HttpPatch]
        [Route("Refresh")]
        public async Task<ActionResult> RefreshAccountToken([FromBody] TokenModelDTO accountToken)
        {
            TokenModelDTO newAccountTokens = await _authenticationService.RefreshToken(accountToken);
            if (newAccountTokens == null)
                return Problem();
            return Ok(new { TokenData = newAccountTokens });
        }

        [Authorize(Policy = "superadmin, admin")]
        [HttpPatch]
        [Route("ChagePermission")]
        public async Task<ActionResult> ChangePermission([FromQuery]string account_id, bool permissionValue)
        {
            if (await _accountService.ChangePermission(account_id, permissionValue))
                return Ok(new { Message = "Changed the user permission." });
            return Problem();
        }

        // WORKS
        [HttpPost]
        [Route("test-message")]
        public ActionResult SendTestMessage(EmailInformation recieverInfo)
        {
            var message = new Message(new string[] { recieverInfo.UserEmail! }, recieverInfo.MailSubject!, recieverInfo.MailBody!);
            if (_emailService.SendEmail(message))
                return Ok();
            return Problem();
        }

        [Authorize]
        [HttpGet]
        [Route("GetAccount")]
        public async Task<ActionResult> GetAccountData()
        {
            var token = Request.Headers.Authorization[0].Replace("Bearer ", "");
            DataTable table = await _accountService.GetAccountData(token);
            if (table != null)
                return Ok(new { AccountData = table });
            return NotFound(new { Message = "User does not exist" });
        }

        [Authorize]
        [HttpPatch]
        [Route("UpdateAccount")]
        public async Task<ActionResult> UpdateAccountInfo([FromBody] AccountModelDTO accountInfo)
        {
            var token = Request.Headers.Authorization[0].Replace("Bearer ", "");
            if (await _accountService.UpdateAccountInfo(token, accountInfo))
                return Ok(new { Message = "Changes have been saved" });
            return Problem();
        }

        [HttpGet]
        [Route("request-code")]
        public async Task<ActionResult> RequestCode([FromQuery] string accountEmail) 
        {
            if (!new EmailAddressAttribute().IsValid(accountEmail))
                return BadRequest(new { Message = "invalidData" });

            string resetValue = await _authenticationService.RequestCode(accountEmail);
            if (resetValue != "NoData" && resetValue != "Problem")
            {
                EmailInformation recieverInfo = new EmailInformation
                {
                    UserEmail = accountEmail,
                    MailSubject = "Reset Code",
                    MailBody = resetValue
                };
                var message = new Message(new string[] { recieverInfo.UserEmail! }, recieverInfo.MailSubject!, recieverInfo.MailBody!);
                if (_emailService.SendEmail(message))
                    return Ok();
            }
            else if (resetValue != "Problem") 
            {
                return NotFound(new { Message = "User not found" });
            }

            return Problem();
        }

        [HttpPatch]
        [Route("password/reset")]
        public async Task<ActionResult> ResetPassword([FromBody] PasswordResetModel payload)
        {
            string returnValue = await _authenticationService.ResetPassword(payload);
            switch (returnValue) {
                case "success":
                    return Ok();
                case "":
                    return Problem();
                default:
                    return BadRequest(new { Message = returnValue });

            };
        }

        [Authorize]
        [HttpPatch]
        [Route("password/change")]
        public async Task<ActionResult> ChangePassword([FromBody] PasswordChangeModel payload)
        {
            var token = Request.Headers.Authorization[0].Replace("Bearer ", "");
            var (passwordChanged, incorrectOldPassword, invalidNewPasword) = await _authenticationService.ChangePassword(payload, token);
            if (passwordChanged)
            {
                return Ok();
            }
            else if (incorrectOldPassword)
            {
                return BadRequest( new { 
                    incorrectOld = true,
                    invalidNew = false
                });
            }
            else if (invalidNewPasword) 
            {
                return BadRequest(new
                {
                    incorrectOld = false,
                    invalidNew = true
                });
            }
            return Problem();
        }

        [Authorize(Policy = "superadmin")]
        [HttpGet]
        [Route("GeSendingMail")]
        public async Task<ActionResult> GetSendingMail()
        {
            DataTable table = await _accountService.FetchSendingMail();

            if (table.Rows.Count > 0)
                return Ok(table);
            return NotFound();
        }

        [Authorize(Policy = "superadmin")]
        [HttpPatch]
        [Route("UpdateSendingMail")]
        public async Task<ActionResult> UpdateSendingMail([FromQuery]string email, [FromBody] PasswordRequest passwordRequest)
        {
            if (!await _accountService.UpdateSendingMail(email, passwordRequest.Password!))
                return Problem();
            return Ok(new { Message = "Successfully updated sending mail!" });
        }

        public class PasswordRequest
        {
            public string? Password { get; set; }
        }
    }
}
