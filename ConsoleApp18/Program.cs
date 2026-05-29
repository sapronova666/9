using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Введите номер задания (1–14): ");
        int n = int.Parse(Console.ReadLine());

        switch (n)
        {
            // 1
            case 1:
                Console.Write("A: ");
                int A1 = int.Parse(Console.ReadLine());
                Console.Write("B: ");
                int B1 = int.Parse(Console.ReadLine());

                int count1 = 0;
                for (int i = A1; i <= B1; i++)
                {
                    Console.Write(i + " ");
                    count1++;
                }
                Console.WriteLine("\nКоличество: " + count1);
                break;

            // 2
            case 2:
                Console.Write("A: ");
                int A2 = int.Parse(Console.ReadLine());
                Console.Write("B: ");
                int B2 = int.Parse(Console.ReadLine());

                int count2 = 0;
                for (int i = B2 - 1; i > A2; i--)
                {
                    Console.Write(i + " ");
                    count2++;
                }
                Console.WriteLine("\nКоличество: " + count2);
                break;

            // 3
            case 3:
                Console.Write("A: ");
                double A3 = double.Parse(Console.ReadLine());
                Console.Write("N: ");
                int N3 = int.Parse(Console.ReadLine());

                double pow = 1;
                for (int i = 0; i < N3; i++)
                    pow *= A3;

                Console.WriteLine("A^N = " + pow);
                break;

            // 4
            case 4:
                Console.Write("A: ");
                double A4 = double.Parse(Console.ReadLine());
                Console.Write("N: ");
                int N4 = int.Parse(Console.ReadLine());

                double res4 = 1;
                for (int i = 1; i <= N4; i++)
                {
                    res4 *= A4;
                    Console.WriteLine($"A^{i} = {res4}");
                }
                break;

            // 5
            case 5:
                Console.Write("A: ");
                double A5 = double.Parse(Console.ReadLine());
                Console.Write("N: ");
                int N5 = int.Parse(Console.ReadLine());

                double sum1 = 1;
                double sum2 = 1;
                double pow5 = 1;

                for (int i = 1; i <= N5; i++)
                {
                    pow5 *= A5;
                    sum1 += pow5;

                    if (i % 2 == 0)
                        sum2 += pow5;
                    else
                        sum2 -= pow5;
                }

                Console.WriteLine("1 + A + ... = " + sum1);
                Console.WriteLine("1 - A + A^2 - ... = " + sum2);
                break;

            // 6
            case 6:
                Console.Write("N: ");
                int N6 = int.Parse(Console.ReadLine());

                int k6 = 1;
                while (3 * k6 <= N6)
                    k6++;

                Console.WriteLine($"K = {k6}, 3K = {3 * k6}");
                break;

            // 7
            case 7:
                Console.Write("N: ");
                int N7 = int.Parse(Console.ReadLine());

                int k7 = 1;
                while (3 * (k7 + 1) < N7)
                    k7++;

                Console.WriteLine($"K = {k7}, 3K = {3 * k7}");
                break;

            // 8
            case 8:
                Console.Write("A (>1): ");
                double A8 = double.Parse(Console.ReadLine());

                double sum8 = 0;
                int n8 = 0;

                while (sum8 <= A8)
                {
                    n8++;
                    sum8 += 1.0 / n8;
                }

                Console.WriteLine($"N = {n8}, сумма = {sum8}");
                break;

            // 9
            case 9:
                Console.Write("N: ");
                int N9 = int.Parse(Console.ReadLine());

                double fact = 1;
                for (int i = 1; i <= N9; i++)
                    fact *= i;

                Console.WriteLine("Факториал = " + fact);
                break;

            // 10
            case 10:
                Console.Write("N: ");
                int N10 = int.Parse(Console.ReadLine());

                double prod = 1;
                for (int i = 1; i <= N10; i++)
                    prod *= (1.0 / i);

                Console.WriteLine("Произведение = " + prod);
                break;

            // 11
            case 11:
                Console.Write("X: ");
                double X11 = double.Parse(Console.ReadLine());
                Console.Write("N: ");
                int N11 = int.Parse(Console.ReadLine());

                double sum11 = 1;
                double pow11 = 1;

                for (int i = 1; i <= N11; i++)
                {
                    pow11 *= X11;
                    sum11 += pow11 / i;
                }

                Console.WriteLine("Сумма = " + sum11);
                break;

            // 12
            case 12:
                Console.Write("X: ");
                double X12 = double.Parse(Console.ReadLine());
                Console.Write("N: ");
                int N12 = int.Parse(Console.ReadLine());

                double sum12 = 0;

                for (int k = 1; k <= N12; k++)
                {
                    double term = Math.Pow(-1, k + 1) * Math.Pow(X12, 2 * k - 1) / (2 * k - 1);
                    sum12 += term;
                }

                Console.WriteLine("Сумма = " + sum12);
                break;

            // 13
            case 13:
                Console.Write("X: ");
                double X13 = double.Parse(Console.ReadLine());
                Console.Write("N: ");
                int N13 = int.Parse(Console.ReadLine());

                double sum13 = 1;

                for (int k = 1; k <= N13; k++)
                {
                    double term = Math.Pow(-1, k) * Math.Pow(X13, 2 * k) / (2 * k);
                    sum13 += term;
                }

                Console.WriteLine("Сумма = " + sum13);
                break;

            // 14 (как у тебя на фото — ln(1+X))
            case 14:
                Console.Write("Введите X (|X| < 1): ");
                double X14 = double.Parse(Console.ReadLine());

                Console.Write("Введите N: ");
                int N14 = int.Parse(Console.ReadLine());

                double sum14 = 0;

                for (int k = 1; k <= N14; k++)
                {
                    double term = Math.Pow(-1, k + 1) * Math.Pow(X14, k) / k;
                    sum14 += term;
                }

                Console.WriteLine($"Приближенное ln(1+X): {sum14}");
                Console.WriteLine($"Точное ln(1+X): {Math.Log(1 + X14)}");
                break;

            default:
                Console.WriteLine("Нет такого задания");
                break;
        }
    }
}