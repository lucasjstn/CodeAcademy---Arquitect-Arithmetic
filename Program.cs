using System;

namespace ArchitectArithmetic
{
    class Program
    {
        public static void Main(string[] args)
        {
            double area1 = Triangle(bottom: 750, height: 500);
            double area2 = Rectangle(width: 1500, length: 2500);
            double area3 = Circle(375) / 2;

            double result = area1 + area2 + area3;

            double flooringMaterialPrice = 180;

            double finalPrice = Math.Round(flooringMaterialPrice * result, 2);

            Console.WriteLine($"the price the flooring material is: {finalPrice}");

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
