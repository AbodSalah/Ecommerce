using ProjectBase.Services.IServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ProjectBase.Services.Services
{
    public class BasicInputSanitizer : IInputSanitizer
    {
        private static readonly Regex HtmlTag = new("<.*?>", RegexOptions.Compiled);

        public string? Clean(string? input)
        {
            if (string.IsNullOrWhiteSpace(input)) return null;
            var s = HtmlTag.Replace(input, "");
            s = s.Replace("\0", "").Trim();
            return s;
        }

        public string? CleanEmail(string? input) => Clean(input);
        public string? CleanPhone(string? input)
        {
            var s = Clean(input);
            if (s == null) return null;
            return Regex.Replace(s, "[^0-9+()\\- ]", "");
        }
    }
}