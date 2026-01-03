using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciple.LiskovSubstitutionPrinciple.GoodExample
{
    public class Square1 : Shape
    {
        public int Side { get; }

        public Square1(int side)
        {
            Side = side;
        }

        public override int Area()
        {
            return Side * Side;
        }
    }
}
