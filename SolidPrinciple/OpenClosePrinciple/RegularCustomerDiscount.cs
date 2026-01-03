using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciple.OpenClosePrinciple
{
    internal class RegularCustomerDiscount : IDiscountStrategy
    {
        public double Calculate(double amount) => amount * 0.05;
        //above is expression-bodied member syntax, equivalent to below

        //public double Calculate(double amount)
        //{
        //    return amount * 0.05;
        //}
    }
}
