using System;

namespace ArchitectArithmetic
{
    class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine(Rectangle(width: 5, length: 4));
            Console.WriteLine(Triangle(height: 9, bottom: 10));
            Console.WriteLine(Circle(radius: 4));
        }

        static double Rectangle(double width, double length)
        {
            return width * length;
        }

        static double Circle(double radius)
        {
            return Math.Pow(radius, 2) * Math.PI;
        }

        static double Triangle(double height, double bottom)
        {
            return height * bottom * 0.5;
        }
    }
}
