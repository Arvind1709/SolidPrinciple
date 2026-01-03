using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciple.Coupling.BadExample
{
    internal class EmailService
    {
        public void Send(string message)
        {
            Console.WriteLine("Email sent");
        }
    }
}
