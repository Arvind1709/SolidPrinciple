using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciple.KudvenkatTutorial.SRP.Bad
{
    internal interface IUser
    {
        bool Login(string username, string password);
        bool Register(string username, string password, string email);

        void LogError(string message);
        bool SendEmail(string to, string subject, string body);
    }
}
