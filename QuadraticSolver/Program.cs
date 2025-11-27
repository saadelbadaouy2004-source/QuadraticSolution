using System;

namespace QuadraticSolver
{
    public class QuadraticEquation
    {
        public static double[] Solve(double a, double b, double c)
        {
            if (a == 0)
                throw new ArgumentException("Coefficient 'a' cannot be zero.");

            double delta = b * b - 4 * a * c;

            if (delta < 0)
                return Array.Empty<double>();

            if (delta == 0)
            {
                double x = -b / (2 * a);
                return new[] { x };
            }

            double sqrtDelta = Math.Sqrt(delta);
            double x1 = (-b - sqrtDelta) / (2 * a);
            double x2 = (-b + sqrtDelta) / (2 * a);

            return new[] { x1, x2 };
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Quadratic Equation Solver");

            Console.Write("Enter a: ");
            double a = double.Parse(Console.ReadLine());

            Console.Write("Enter b: ");
            double b = double.Parse(Console.ReadLine());

            Console.Write("Enter c: ");
            double c = double.Parse(Console.ReadLine());

            var result = QuadraticEquation.Solve(a, b, c);

            if (result.Length == 0)
                Console.WriteLine("No real roots.");
            else if (result.Length == 1)
                Console.WriteLine($"One real root: x = {result[0]}");
            else
                Console.WriteLine($"Two real roots: x1 = {result[0]}, x2 = {result[1]}");
        }
    }
}

