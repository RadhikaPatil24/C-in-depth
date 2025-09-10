using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Depth.Shape_Designer
{
    internal class Rectangle : Shape, IDrawable
    {
        private double width;
        private double length;

        public Rectangle(double width, double length)
        {
            if (width <= 0 && length <= 0)
            {
                throw new ArgumentException("Invalid width or length");
            }
            this.width = width;
            this.length = length;

        }
        public override double GetArea()
        {
            return width * length;
        }

        public void Draw()
        {
            Console.WriteLine("Drawing Rectangle: ");
        }
    }
}

