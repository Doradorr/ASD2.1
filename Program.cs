using System;

namespace Lab2_1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            double a = 0.0;
            double b = 2.0;
            double h = 1.0;

            Console.WriteLine("=== ЛР 2.1 ===");
            Console.WriteLine("Інтеграл: ∫(x² + 2x + 1)dx");
            Console.WriteLine($"Проміжок: [{a}; {b}]");
            Console.WriteLine($"Крок h = {h}\n");

            double rectangleResult =
                RectangleMethod(a, b, h);

            double trapezoidResult =
                TrapezoidMethod(a, b, h);

            double simpsonResult =
                SimpsonMethod(a, b, h);

            Console.WriteLine(
                $"Метод прямокутників: " +
                $"{rectangleResult:F4}");

            Console.WriteLine(
                $"Метод трапецій: " +
                $"{trapezoidResult:F4}");

            Console.WriteLine(
                $"Метод Сімпсона: " +
                $"{simpsonResult:F4}");

            Console.WriteLine(
                "\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
        }

        // Функція f(x)
        static double Function(double x)
        {
            return x * x + 2 * x + 1;
        }

        // Метод прямокутників
        static double RectangleMethod(
            double a,
            double b,
            double h)
        {
            double sum = 0;

            for (double x = a;
                 x < b;
                 x += h)
            {
                sum +=
                    Function(x) * h;
            }

            return sum;
        }

        // Метод трапецій
        static double TrapezoidMethod(
            double a,
            double b,
            double h)
        {
            double sum =
                (Function(a) +
                Function(b)) / 2;

            for (double x = a + h;
                 x < b;
                 x += h)
            {
                sum += Function(x);
            }

            return sum * h;
        }

        // Метод Сімпсона
        static double SimpsonMethod(
            double a,
            double b,
            double h)
        {
            int n =
                (int)((b - a) / h);

            if (n % 2 != 0)
            {
                Console.WriteLine(
                    "Для методу Сімпсона " +
                    "кількість інтервалів " +
                    "має бути парною.");

                return 0;
            }

            double sum =
                Function(a) +
                Function(b);

            for (int i = 1;
                 i < n;
                 i++)
            {
                double x =
                    a + i * h;

                if (i % 2 == 0)
                {
                    sum +=
                        2 * Function(x);
                }
                else
                {
                    sum +=
                        4 * Function(x);
                }
            }

            return
                (h / 3) * sum;
        }
    }
}
