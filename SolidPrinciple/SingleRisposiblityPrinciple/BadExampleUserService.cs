using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciple.SingleRisposiblityPrinciple
{
    internal class BadExampleUserService
    {
        public void CreateUser(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                Console.WriteLine("Invalid username");
                return;
            }

            // Save user to database
            Console.WriteLine("User saved to database");

            // Logging
            Console.WriteLine("User created: " + username);
        }
        //❌ Problems

        //Business logic + validation + logging in one class

        //Multiple reasons to change

        //Hard to test and extend
    }
}
