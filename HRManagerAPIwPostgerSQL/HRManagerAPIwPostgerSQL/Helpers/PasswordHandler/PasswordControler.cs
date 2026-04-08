using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Text;

namespace HRManagerAPIwPostgerSQL.Helpers.PasswordHandler
{
    public class PasswordControler : IPasswordControler
    {
        private static RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider();
        private static readonly int SaltSize = 16;
        private static readonly int HashSize = 20;
        private static readonly int Iterations = 10000;

        public string HashPassword(string password) {

            byte[] salt;
            rng.GetBytes(salt = new byte[SaltSize]);
            var key = new Rfc2898DeriveBytes(password, salt, Iterations);
            var hash = key.GetBytes(HashSize);

            var HashBytes = new byte[SaltSize + HashSize];
            Array.Copy(salt, 0, HashBytes, 0, SaltSize);
            Array.Copy(hash, 0, HashBytes, SaltSize, HashSize);

            var base64Hash = Convert.ToBase64String(HashBytes);
            return base64Hash;
        }

        public bool VerifyPassword(string password, string base64Hash) {

            var HashBytes = Convert.FromBase64String(base64Hash);
            
            var salt = new byte[SaltSize];
            Array.Copy(HashBytes, 0, salt, 0, SaltSize);

            var key = new Rfc2898DeriveBytes(password, salt, Iterations);
            byte[] hash = key.GetBytes(HashSize);

            for (var i = 0; i < HashSize; i++)
            {
                if (HashBytes[i + SaltSize] != hash[i]) {
                    return false;
                }
            }

            return true;
        }
        public string CreatePassword(string email)
        {
            var rand = new Random();
            byte[] bytes = Encoding.UTF8.GetBytes(email.Trim('\0'));
            byte[] hash = SHA256.Create().ComputeHash(bytes);
            rand.NextBytes(hash);
            string base64Email = Convert.ToBase64String(hash);
            base64Email = base64Email.Substring(0, 9);

            return base64Email;
        }
        public string CheckPasswordStrength(string password)
        {
            StringBuilder sb = new StringBuilder();
            if (password.Length < 8)
            {
                sb.Append("Minimal password length should be 8!" + Environment.NewLine);
            }

            if (!(Regex.IsMatch(password, "[a-z]") && Regex.IsMatch(password, "[A-Z]")
                && Regex.IsMatch(password, "[0-9]")))
            {
                sb.Append("Password should be Alphanumeric!" + Environment.NewLine);
            }

            if (!Regex.IsMatch(password, "[@,!,#,$,%,^,&,*,(,),_,+,\\[,\\],{,},?,:,;,|,',\\,.,/,~,`,\\-,=]"))
            {
                sb.Append("Password should containe special characters!" + Environment.NewLine);
            }

            return sb.ToString();
        }
    }
}
