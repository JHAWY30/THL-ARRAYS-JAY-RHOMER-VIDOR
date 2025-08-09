using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace THL_ACT_12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            float[] sales = new float[12];
            string[] months = { "January", "February", "March", "April", "May", "June",
                            "July", "August", "September", "October", "November", "December" };

            Console.WriteLine("Enter sales for each month:");

            for (int i = 0; i < 12; i++)
            {
                Console.Write($"{months[i]}: ");
                sales[i] = float.Parse(Console.ReadLine());
            }

          //IDETIFY THE HIGHEST PAID OF THE MONTHS
            float highest = sales[0];
            float lowest = sales[0];
            int highestMonthIndex = 0;
            int lowestMonthIndex = 0;
            float total = 0;

            for (int i = 0; i < 12; i++)
            {
                total += sales[i];

                if (sales[i] > highest)
                {
                    highest = sales[i];
                    highestMonthIndex = i;
                }

                if (sales[i] < lowest)
                {
                    lowest = sales[i];
                    lowestMonthIndex = i;
                }
            }
            //RUSULTS
            float average = total / 12;

            Console.WriteLine("\nSales Summary:");
            Console.WriteLine($"Highest Sales: {months[highestMonthIndex]} → {highest}");
            Console.WriteLine($"Lowest Sales: {months[lowestMonthIndex]} → {lowest}");
            Console.WriteLine($"Average Sales: {average}");
        }
    }
}
