using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciple.SingleRisposiblityPrinciple
{
    internal class UserLogger
    {
        public void Log(string message)
        {
            Console.WriteLine(message);
        }
    }
}
