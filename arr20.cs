using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace thl_act_20
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] words = new string[5];

            Console.WriteLine("Enter 5 Words:");

            for (int i = 0; i < words.Length; i++)
            {
                Console.Write($"Word #{i + 1}: ");
                words[i] = Console.ReadLine();
            }

            Console.WriteLine("\nPalindrome Check:");
            for (int i = 0; i < words.Length; i++)
            {
                string original = words[i].ToLower();
                string reversed = "";


                for (int j = original.Length - 1; j >= 0; j--)
                {
                    reversed += original[j];
                }
                if (original == reversed)
                {
                    Console.WriteLine($"{words[i]} → Palindrome");
                }
                else
                {
                    Console.WriteLine($"{words[i]} → Not a Palindrome");
                }
            }
        }
    }
}
    
