using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace HRManagerAPIwPostgerSQL.Helpers.InputValidator
{
    public class ValidateUnathorizedInputs
    {
        public static bool ValidateData(string data)
        {
            Regex regex = new Regex("[@,!,#,$,%,^,&,*,_,\\[,\\],{,},?,:,;,|,',\\,.,/,~,`,\\-,=,<,>]");
            string replacement = regex.Replace(data, "");
            if (data.Length > replacement.Length)
                return false;
            return true;
        }
    }
}
