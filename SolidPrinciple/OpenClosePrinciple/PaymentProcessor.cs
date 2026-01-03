using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciple.OpenClosePrinciple
{
    internal class PaymentProcessor
    {
        public void ProcessPayment(IPaymentMethod paymentMethod, double amount)
        {
            paymentMethod.Pay(amount);
        }

        //“Instead of modifying the payment processor for each payment type,
        //I depend on an abstraction.
        //New payment methods are added by creating new classes,
        //so the processor is closed for modification but open for extension.”



        //var processor = new PaymentProcessor();

        //processor.Process(new CreditCardPayment(), 500);
        //processor.Process(new UpiPayment(), 1200);
        //processor.Process(new NetBankingPayment(), 2000);

        //Console.ReadLine();
    }
}
