using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace THL_ACT_10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double[] heights = new double[6];
            int shortCount = 0;
             int  avgCount = 0;
              int  tallCount = 0;

            Console.WriteLine("Enter the Heights of 6 people (in cm):");

            for (int i = 0; i < heights.Length; i++)
            {
                Console.Write($"Height #{i + 1}: ");
                heights[i] = double.Parse(Console.ReadLine());
            }

            Console.WriteLine("\nClassification:");
            for (int i = 0; i < heights.Length; i++)
            {
                if (heights[i] < 150)
                {
                    Console.WriteLine($"Person #{i + 1}: {heights[i]} cm → Short");
                    shortCount++;
                }
                else if (heights[i] <= 170)
                {
                    Console.WriteLine($"Person #{i + 1}: {heights[i]} cm → Average");
                    avgCount++;
                }
                else
                {
                    Console.WriteLine($"Person #{i + 1}: {heights[i]} cm → Tall");
                    tallCount++;
                }
            }

            Console.WriteLine("\nTotals:");
            Console.WriteLine($"Short: {shortCount}");
            Console.WriteLine($"Average: {avgCount}");
            Console.WriteLine($"Tall: {tallCount}");
        }
    }
}
    

