using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciple.SingleRisposiblityPrinciple
{
    internal class UserRepository
    {
        public void Save(string username)
        {
            // Simulate DB save
            Console.WriteLine("User saved to database");
        }
    }
}
