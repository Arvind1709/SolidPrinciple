using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciple.OpenClosePrinciple
{
    internal class DiscountCalculator
    {
        public double CalculateDiscount(IDiscountStrategy discount, double amount)
        {
            return discount.Calculate(amount);
        }

        //“Instead of modifying the calculator for every new rule,
        //I use polymorphism.
        //The calculator depends on an abstraction,
        //so it remains closed for modification but open for extension.”




        //var calculator = new DiscountCalculator();

        //double regular = calculator.CalculateDiscount(
        //    new RegularCustomerDiscount(), 1000);

        //double premium = calculator.CalculateDiscount(
        //    new PremiumCustomerDiscount(), 1000);

        //double vip = calculator.CalculateDiscount(
        //    new VipCustomerDiscount(), 1000);

        //Console.WriteLine(regular); // 50
        //Console.WriteLine(premium); // 100
        //Console.WriteLine(vip);     // 200

        //Console.ReadLine();

    }
}
