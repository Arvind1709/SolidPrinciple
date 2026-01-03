using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciple.LiskovSubstitutionPrinciple.BadExample
{
    internal class Square : Rectangle
    {
        public override int Width
        {
            set
            {
                base.Width = value;
                base.Height = value;
            }
        }

        public override int Height
        {
            set
            {
                base.Height = value;
                base.Width = value;
            }
        }

        public void CalculateAreaOfRectangle(Rectangle rectangle)
        {
            rectangle.Width = 5;
            rectangle.Height = 10;

            Console.WriteLine(" Result Rectangle is : " + rectangle.Area());
        }
        public void CalculateAreaOfSquare(Square square)
        {
            square.Width = 5;
            square.Height = 10;

            Console.WriteLine(" Result Square is : " + square.Area());
        }
    }
}
