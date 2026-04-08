using System.Security.Cryptography;
using System.Text;

namespace HRManagerAPIwPostgerSQL.Helpers.CodeGenerator
{
    public class CODEGenerator : ICodeGenerator
    {
        public string GenerateSecurityCode()
        {
            string key = "secretHRManagerKey.......";
            var rand = new Random();
            byte[] bytes = Encoding.UTF8.GetBytes(key.Trim('\0'));
            byte[] hash = SHA256.Create().ComputeHash(bytes);
            rand.NextBytes(hash);
            string base64Convert = Convert.ToBase64String(hash);
            base64Convert = base64Convert.Substring(0, 6);
            string base64Code = string.Empty;
            foreach (char c in base64Convert)
            {
                base64Code += char.ToUpper(c);
            }

            return base64Code;
        }
    }
}
