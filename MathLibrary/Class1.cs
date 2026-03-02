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
            if (n < 0)
                throw new ArgumentException("Число должно быть неотрицательным.");

            checked
            {
                long result = 1;

                for (int i = 1; i <= n; i++)
                {
                    result *= i;
                }

                return result;
            }
        }

        public static bool SolveQuadratic( double a, double b, double c, out double? x1, out double? x2)
        {
            x1 = null;
            x2 = null;

            if (a == 0)
                throw new ArgumentException("Коэффициент 'a' не может быть равен 0.");

            double discriminant = b * b - 4 * a * c;

            if (discriminant < 0)
                return false;

            double sqrtD = Math.Sqrt(discriminant);
            double denominator = 2 * a;

            x1 = (-b + sqrtD) / denominator;
            x2 = (-b - sqrtD) / denominator;

            return true;
        }

    }
}