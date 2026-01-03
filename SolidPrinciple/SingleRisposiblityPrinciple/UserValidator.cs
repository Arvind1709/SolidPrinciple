using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciple.SingleRisposiblityPrinciple
{
    internal class UserValidator
    {
        public bool IsValid(string username)
        {
            return !string.IsNullOrWhiteSpace(username);
        }
    }
}
