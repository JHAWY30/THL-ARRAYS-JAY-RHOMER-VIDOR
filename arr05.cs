using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace THL_ACT_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = new int[10];
            int evenCount = 0, oddCount = 0, divisibleBy5Count = 0;

            
            for (int i = 0; i < numbers.Length; i++)
            {
                Console.Write($"Enter Integer {i + 1}: ");
                numbers[i] = int.Parse(Console.ReadLine());
            }

            
            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] % 2 == 0)
                    evenCount++;
                else
                    oddCount++;

                if (numbers[i] % 5 == 0)
                    divisibleBy5Count++;
            }

            // Output results
            Console.WriteLine("\nResults:");
            Console.WriteLine($"Even numbers: {evenCount}");
            Console.WriteLine($"Odd numbers: {oddCount}");
            Console.WriteLine($"Divisible by 5: {divisibleBy5Count}");
        }
    }
}
