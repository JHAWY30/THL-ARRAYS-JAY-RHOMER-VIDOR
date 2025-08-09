using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace THL_ACT_19
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] categories = { "Food", "Rent", "Utilities", "Transport", "Others" };
            double[] expenses = new double[5];
            double monthlyIncome = 25000;

            Console.WriteLine("Enter Budget for each Aategory:");

            for (int i = 0; i < categories.Length; i++)
            {
                while (true)
                {
                    Console.Write($"{categories[i]}: ");
                    if (double.TryParse(Console.ReadLine(), out double amount) && amount >= 0)
                    {
                        expenses[i] = amount;
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid input!.");
                    }
                }
            }
            double total = 0;
            double maxExpense = expenses[0];
            int maxIndex = 0;

            for (int i = 0; i < expenses.Length; i++)
            {
                total += expenses[i];
                if (expenses[i] > maxExpense)
                {
                    maxExpense = expenses[i];
                    maxIndex = i;
                }
            }

            Console.WriteLine($"\nTotal Budget: {total}");

            if (total > monthlyIncome)
            {
                Console.WriteLine($"⚠ Over budget by {total - monthlyIncome}!");
                Console.WriteLine($"Suggestion: Reduce expenses in '{categories[maxIndex]}' (currently {maxExpense}).");
            }
            else
            {
                Console.WriteLine("✅ Within budget.");
            }
        }
    }
}
