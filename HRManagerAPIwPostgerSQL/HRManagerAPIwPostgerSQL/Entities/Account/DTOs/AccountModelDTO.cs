using HRManagerAPIwPostgerSQL.Helpers.InputValidator;
using System.ComponentModel.DataAnnotations;

namespace HRManagerAPIwPostgerSQL.Entities.Account.DTOs
{
    public record AccountModelDTO
    {
        private string _FirstName { get; set; } = string.Empty;
        private string _LastName { get; set; } = string.Empty;
        private string _AccountName { get; set; } = string.Empty;
        private string _AccountEmail { get; set; } = string.Empty;

        public string FirstName
        {
            get => _FirstName;
            set
            {
                if (string.IsNullOrEmpty(value) || ValidateUnathorizedInputs.ValidateData(value))
                    _FirstName = value;
                else
                    throw new ArgumentException("Invalid data format.", nameof(FirstName));
            }
        }

        public string LastName
        {
            get => _LastName;
            set
            {
                if (string.IsNullOrEmpty(value) || ValidateUnathorizedInputs.ValidateData(value))
                    _LastName = value;
                else
                    throw new ArgumentException("Invalid data format.", nameof(LastName));
            }
        }

        public string AccountName
        {
            get => _AccountName;
            set 
            {
                if (string.IsNullOrEmpty(value) || new EmailAddressAttribute().IsValid(value) || ValidateUnathorizedInputs.ValidateData(value))
                    _AccountName = value;
                else
                    throw new ArgumentException("Invalid data format.", nameof(AccountName));
            }
        }

        public string AccountEmail
        {
            get => _AccountEmail;
            set
            {
                if (string.IsNullOrEmpty(value) || new EmailAddressAttribute().IsValid(value))
                    _AccountEmail = value;
                else
                    throw new ArgumentException("Invalid data format.", nameof(AccountEmail));
            }
        }
        public string Password { get; set; } = string.Empty;
    }
}
