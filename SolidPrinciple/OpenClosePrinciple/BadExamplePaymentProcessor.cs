using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciple.OpenClosePrinciple
{
    internal class BadExamplePaymentProcessor
    {
        public void Process(string paymentType, double amount)
        {
            if (paymentType == "CreditCard")
            {
                Console.WriteLine($"Paid {amount} using Credit Card");
            }
            else if (paymentType == "UPI")
            {
                Console.WriteLine($"Paid {amount} using UPI");
            }
            else if (paymentType == "NetBanking")
            {
                Console.WriteLine($"Paid {amount} using Net Banking");
            }
        }
        //❌ Why bad?

        //if / else keeps growing
        
        //High risk of bugs
        
        //Not extensible
        
        //Breaks OCP
    }
}
