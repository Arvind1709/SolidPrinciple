using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciple.OpenClosePrinciple
{
    internal class FestivalDiscount : IDiscountStrategy
    {
        public double Calculate(double amount) => amount * 0.30;
        //above is expression-bodied member syntax, equivalent to below

        //public double Calculate(double amount)
        //{
        //    return amount * 0.30;
        //}

    }
    //✅ Existing code untouched
}
