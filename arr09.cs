using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace THL_ACT_9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = new int[3];

            // Input 3 numbers
            Console.WriteLine("Enter 3 Numbers:");
            for (int i = 0; i < numbers.Length; i++)
            {
                Console.Write($"Number #{i + 1}: ");
                numbers[i] = int.Parse(Console.ReadLine());
            }

            // Generate multiplication tables
            Console.WriteLine("\nMultiplication Tables:");
            for (int i = 0; i < numbers.Length; i++)
            {
                Console.WriteLine($"\nTable for {numbers[i]}:");
                for (int j = 1; j <= 10; j++)
                {
                    Console.WriteLine($"{numbers[i]} x {j} = {numbers[i] * j}");
                }
            }
        }
    }
}
