using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace THL_ACT_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] ages = new int[5];
            int teenCount = 0;

            for (int i = 0; i < ages.Length; i++)
            {
                bool valid = false;
                while (!valid)
                {
                    Console.Write($"Enter age for customer: {i + 1} (10-99): ");
                    if (int.TryParse(Console.ReadLine(), out int age))
                    {
                        if (age >= 10 && age <= 99)
                        {
                            ages[i] = age;
                            valid = true;
                        }
                        else
                        {
                            Console.WriteLine("INVALID AGE. Please enter a value between 10 and 99.");
                       
                    }
                }
            }

            Console.WriteLine("\nList of valid ages: ");
            foreach (int age in ages)
            {
                Console.Write(age + " ");
                if (age >= 13 && age <= 19)
                {
                    teenCount++;
                }
            }

            Console.WriteLine($"\nNumber of teenagers: {teenCount}");
        }
    }
    }
}
