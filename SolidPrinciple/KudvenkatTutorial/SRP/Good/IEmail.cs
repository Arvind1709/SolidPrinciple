using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciple.KudvenkatTutorial.SRP.Good
{
    internal interface IEmail
    {
        bool SendEmail(string to, string subject, string body);
        //bool sendEmail(string emailContent);
    }
}
