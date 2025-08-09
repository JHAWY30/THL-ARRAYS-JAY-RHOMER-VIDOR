using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace THL_ACT_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double[] celsiusTemps = new double[5];

           
            for (int i = 0; i < celsiusTemps.Length; i++)
            {
                Console.Write($"Enter temperature {i + 1} in Celsius: ");
                celsiusTemps[i] = double.Parse(Console.ReadLine());
            }

            Console.WriteLine("\nResults:");
            for (int i = 0; i < celsiusTemps.Length; i++)
            {
                double celsius = celsiusTemps[i];
                double fahrenheit = (celsius * 9 / 5) + 32;
                string category;

                
                if (celsius < 15)
                    category = "Cold";
                else if (celsius <= 30)
                    category = "Warm";
                else
                    category = "Hot";

                // Output
                Console.WriteLine($"Celsius: {celsius}°C → Fahrenheit: {fahrenheit:F1}°F → Category: {category}");
            }
        }
    }
}
