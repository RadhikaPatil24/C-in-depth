using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Depth.Shape_Designer
{
    enum ShapeType
    {
        Circle = 1,
        Rectangle = 2,
        Quit = 3
    }
    public class ShapeDesign
    {
        static ShapeType GetShapeTypeFromChoice(int choice)
        {
            if (Enum.IsDefined(typeof(ShapeType), choice))
                return (ShapeType)choice;
            else
                return ShapeType.Quit; // default to quit if invalid
        }
        public static void ShapeMain()
        {
            var shapes = new List<Shape>();


            while (true)
            {
                Console.WriteLine("\nSelect an option:");
                Console.WriteLine("1. Circle");
                Console.WriteLine("2. Rectangle");
                Console.WriteLine("3. Quit");
                Console.Write("Enter your choice: ");

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Invalid input. Please enter a number.");
                    continue;
                }

                ShapeType shapeType = GetShapeTypeFromChoice(choice);

                try
                {
                    if (shapeType == ShapeType.Quit)
                        break;

                    switch (shapeType)
                    {
                        case ShapeType.Circle:
                            Console.Write("Enter radius: ");
                            double radius = double.Parse(Console.ReadLine());
                            shapes.Add(new Circle(radius));
                            break;

                        case ShapeType.Rectangle:
                            Console.Write("Enter width: ");
                            double width = double.Parse(Console.ReadLine());
                            Console.Write("Enter height: ");
                            double height = double.Parse(Console.ReadLine());
                            shapes.Add(new Rectangle(width, height));
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }

            Console.WriteLine("\nResults:");
            foreach (Shape s in shapes)
            {
                if (s is IDrawable d)
                {
                    d.Draw();
                    Console.WriteLine($" | Area: {s.GetArea():F2}");
                }
            }

        }
    }
}
