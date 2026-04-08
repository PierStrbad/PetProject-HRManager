namespace HRManagerAPIwPostgerSQL.Helpers.PasswordHandler
{
    public interface IPasswordControler
    {
        public string HashPassword(string password);
        public bool VerifyPassword(string password, string base64Hash);
        string CreatePassword(string email);
        string CheckPasswordStrength(string password);
    }
}
