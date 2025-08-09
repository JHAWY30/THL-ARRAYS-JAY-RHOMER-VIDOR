using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace THL_ACT_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] names = new string[3];

           
            for (int i = 0; i < names.Length; i++)
            {
                Console.Write($"Enter Name {i + 1}: ");
                names[i] = Console.ReadLine();
            }

            Console.WriteLine("\nResults:");
            for (int i = 0; i < names.Length; i++)
            {
                string name = names[i];

               
                char firstChar = name[0];
                char lastChar = name[name.Length - 1];

              
                char firstUpper = char.ToUpper(firstChar);
                char lastUpper = char.ToUpper(lastChar);

                
                Console.WriteLine($"Original: {name}");
                Console.WriteLine($"First Character: {firstChar} (Uppercase: {firstUpper})");
                Console.WriteLine($"Last Character: {lastChar} (Uppercase: {lastUpper})");
                Console.WriteLine();
            }
        }
    }
}
    

