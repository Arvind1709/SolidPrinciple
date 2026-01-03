using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciple.OpenClosePrinciple
{
    internal class BadExampleDiscountCalculator
    {
        public double Calculate(string customerType, double amount)
        {
            if (customerType == "Regular")
                return amount * 0.05;
            else if (customerType == "Premium")
                return amount * 0.10;
            else if (customerType == "VIP")
                return amount * 0.20;

            return 0;
        }

        //❌ Problems

        //Adding a new customer type = edit this class

        //Risk of breaking existing logic

        //Violates OCP
    }
}
