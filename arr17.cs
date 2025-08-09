using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace THL_ACT_17
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = new int[8];

            Console.WriteLine("Enter 8 Whole Numbers:");

            for (int i = 0; i < numbers.Length; i++)
            {
                while (true)
                {
                    Console.Write($"Number #{i + 1}: ");
                    if (int.TryParse(Console.ReadLine(), out int num))
                    {
                        numbers[i] = num;
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid input!");
                    }
                }
            }

            Console.WriteLine("\nNumber Analysis:");
            for (int i = 0; i < numbers.Length; i++)
            {
                int num = numbers[i];

                
                bool isPrime = IsPrime(num);
                string binary = Convert.ToString(num, 2);
                string evenOdd = (num % 2 == 0) ? "Even" : "Odd";

                Console.WriteLine($"Number: {num} → Prime: {isPrime} | Binary: {binary} | {evenOdd}");
            }
        }

        static bool IsPrime(int n)
        {
            if (n <= 1) return false;
            if (n == 2) return true;
            if (n % 2 == 0) return false;

            for (int i = 3; i <= Math.Sqrt(n); i += 2)
            {
                if (n % i == 0) return false;
            }
            return true;
        }
    }
}
    