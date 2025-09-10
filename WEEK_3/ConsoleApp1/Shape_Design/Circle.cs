using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Depth.Shape_Designer
{
    internal class Circle : Shape, IDrawable
    {
        private double radius;
        private const double pi = 3.14159;

        public Circle(double radius)
        {
            if (radius < 0)
            {
                throw new ArgumentException("Radius must be Positive");
            }
            this.radius = radius;
        }
        public override double GetArea()
        {
            return pi * radius * radius;
        }

        public void Draw()
        {
            Console.WriteLine("Drawing Circle: ");
        }
    }
}
