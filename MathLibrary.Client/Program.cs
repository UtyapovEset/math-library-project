namespace MathLibrary.Client
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Демонстрация работы MathLibrary.dll ===\n");

            double x = 10, y = 4;

            Console.WriteLine($"Сложение: {x} + {y} = {Calculator.Add(x, y)}");
            Console.WriteLine($"Вычитание: {x} - {y} = {Calculator.Subtract(x, y)}");
            Console.WriteLine($"Умножение: {x} * {y} = {Calculator.Multiply(x, y)}");

            try
            {
                Console.WriteLine($"Деление: {x} / {y} = {Calculator.Divide(x, y)}");
                Calculator.Divide(x, 0);
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Console.WriteLine("\n--- Проверка чисел на простоту ---");
            int[] numbersToCheck = { 1, 2, 3, 4, 17, 25, 97 };
            foreach (int num in numbersToCheck)
            {
                bool isPrime = Calculator.IsPrime(num);
                Console.WriteLine($"Число {num} является простым? -> {isPrime}");
            }

            Console.WriteLine("\n--- Демонстрация расширенного функционала ---");
            Console.WriteLine($"Возведение в степень: 2^10 = {Calculator.Power(2, 10)}");
            Console.WriteLine($"Факториал 5: {Calculator.Factorial(5)}");

            double? root1, root2;
            bool hasRoots = Calculator.SolveQuadratic(1, -3, 2, out root1, out root2);
            Console.WriteLine($"Квадратное уравнение x^2 - 3x + 2 = 0. Корни: {hasRoots}, x1={root1}, x2={root2}");
        }
    }
}
