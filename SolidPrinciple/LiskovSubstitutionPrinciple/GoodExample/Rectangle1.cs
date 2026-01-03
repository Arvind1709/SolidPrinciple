using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciple.LiskovSubstitutionPrinciple.GoodExample
{
    public class Rectangle1 : Shape
    {
        public int Width { get; }
        public int Height { get; }

        public Rectangle1(int width, int height)
        {
            Width = width;
            Height = height;
        }

        public override int Area()
        {
            return Width * Height;
        }

    }
}
