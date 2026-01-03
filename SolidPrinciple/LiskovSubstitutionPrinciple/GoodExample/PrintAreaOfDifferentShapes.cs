using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciple.LiskovSubstitutionPrinciple.GoodExample
{
    internal class PrintAreaOfDifferentShapes
    {
        public  void PrintArea(Shape shape)
        {
            Console.WriteLine("Result is for : "+ shape.Area());
        }
    }
}
