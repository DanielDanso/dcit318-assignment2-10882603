
using System;

namespace OOP_AbstractClass_Method
{
    // Abstract base class
    abstract class Shape
    {
        public abstract double GetArea();
    }

    // Derived class: Circle
    class Circle : Shape
    {
        public double Radius { get; set; }

        public Circle(double radius)
        {
            Radius = radius;
        }

        public override double GetArea()
        {
            return Math.PI * Radius * Radius;
        }
    }

    // Derived class: Rectangle
    class Rectangle : Shape
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public Rectangle(double width, double height)
        {
            Width = width;
            Height = height;
        }

        public override double GetArea()
        {
            return Width * Height;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Create Circle with radius 5
            Shape circle = new Circle(5);
            Console.WriteLine($"Area of Circle: {circle.GetArea()}");

            // Create Rectangle with width 4 and height 6
            Shape rectangle = new Rectangle(4, 6);
            Console.WriteLine($"Area of Rectangle: {rectangle.GetArea()}");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
