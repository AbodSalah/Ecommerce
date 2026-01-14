using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectBase.Services.IServices
{
    public interface IInputSanitizer
    {
        string? Clean(string? input);
        string? CleanEmail(string? input);
        string? CleanPhone(string? input);
    }
}
