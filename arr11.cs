using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace THL_ACT_11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] names = new string[10];
            int[] ages = new int[10];

            Console.WriteLine("Enter Details for 10 citizens:");

            for (int i = 0; i < 10; i++)
            {
                Console.Write($"Name of citizen #{i + 1}: ");
                names[i] = Console.ReadLine();

                int age;
                while (true)
                {
                    Console.Write($"Age of {names[i]}: ");
                    if (int.TryParse(Console.ReadLine(), out age) && age >= 0 && age <= 120)
                    {
                        ages[i] = age;
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid age! Please enter a value between 0 and 120.");
                    }
                }
            }

            Console.WriteLine("\nVoting Eligibility & Category:");
            for (int i = 0; i < 10; i++)
            {
                if (ages[i] < 18)
                {
                    Console.WriteLine($"{names[i]}, Age: {ages[i]} → Not Eligible to Vote");
                }
                else
                {
                    string category;
                    if (ages[i] <= 30)
                        category = "Young Voter";
                    else if (ages[i] <= 59)
                        category = "Mid-age Voter";
                    else
                        category = "Senior Voter";

                    Console.WriteLine($"{names[i]}, Age: {ages[i]} → Eligible ({category})");
                }
            }
        }
    }
}
