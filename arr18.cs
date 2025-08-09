using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace THL_ACT_18
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] passwords = new string[5];

            Console.WriteLine("Enter 5 Passwords:");

            for (int i = 0; i < passwords.Length; i++)
            {
                Console.Write($"Password #{i + 1}: ");
                passwords[i] = Console.ReadLine();
            }

            Console.WriteLine("\nPassword Strength Check:");
            for (int i = 0; i < passwords.Length; i++)
            {
                string pwd = passwords[i];
                bool hasUpper = false, hasDigit = false, hasSpecial = false;

                // Check each character
                foreach (char c in pwd)
                {
                    if (char.IsUpper(c)) hasUpper = true;
                    else if (char.IsDigit(c)) hasDigit = true;
                    else if (!char.IsLetterOrDigit(c)) hasSpecial = true;
                }

                // Classification
                if (pwd.Length < 8)
                {
                    Console.WriteLine($"Password #{i + 1}: Invalid (Too short)");
                }
                else if (hasUpper && hasDigit && hasSpecial)
                {
                    Console.WriteLine($"Password #{i + 1}: Strong");
                }
                else
                {
                    Console.WriteLine($"Password #{i + 1}: Weak");
                }
            }
        }
    }
}
