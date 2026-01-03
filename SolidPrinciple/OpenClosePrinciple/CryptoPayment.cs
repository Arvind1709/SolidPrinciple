using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciple.OpenClosePrinciple
{
    internal class CryptoPayment : IPaymentMethod
    {
        public void Pay(double amount)
        {
            Console.WriteLine($"Paid {amount} using Cryptocurrency");
        }
        //processor.Process(new CryptoPayment(), 3000);
        //✔ Existing code untouched
        //✔ OCP satisfied
    }
}
