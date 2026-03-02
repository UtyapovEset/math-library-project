using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MathLibrary
{
    public class Calculator
    {
        public static double Add(double a, double b) => a + b;

        public static double Subtract(double a, double b) => a - b;

        public static double Multiply(double a, double b) => a * b;

        public static double Divide(double a, double b)
        {
            if (b == 0) throw new DivideByZeroException("Делитель не может быть равен нулю."); 
            return a / b;
        }

        public static bool IsPrime(int number)
        {
            if (number < 2) return false;
            for (int i = 2; i <= Math.Sqrt(number); i++)
            {
                if (number % i == 0) return false;
            }
            return true;
        }

        public static double Power(double number, double power) => Math.Pow(number, power);

        public static long Factorial(int n)
        {
            if (n < 0) throw new ArgumentException("Число должно быть неотрицательным.");
            long result = 1;
            for (int i = 1; i <= n; i++) result *= i;
            return result;
        }

        public static bool SolveQuadratic(double a, double b, double c, out double? x1, out double? x2)
        {
            double d = b * b - 4 * a * c;
            x1 = x2 = null;
            if (d < 0) return false;

            x1 = (-b + Math.Sqrt(d)) / (2 * a);
            x2 = (-b - Math.Sqrt(d)) / (2 * a);
            return true;
        }

        public static double CircleArea(double radius)
        {
            if (radius < 0)
                throw new ArgumentException("Радиус не может быть отрицательным");
            return Math.PI * radius * radius;
        }

        public static double CelsiusToFahrenheit(double celsius)
        {
            return celsius * 9 / 5 + 32;
        }

        public static double Hypotenuse(double a, double b)
        {
            if (a < 0 || b < 0)
                throw new ArgumentException("Катеты не могут быть отрицательными");
            return Math.Sqrt(a * a + b * b);
        }
    }
}