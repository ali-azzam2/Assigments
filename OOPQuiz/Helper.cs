using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPQuiz
{
    internal static class Helper
    {
        public static int GetValidatedInput(string prompt, int min, int max)
        {
            int value;
            bool isValid;
            do
            {
                Console.WriteLine(prompt);
                isValid = int.TryParse(Console.ReadLine(), out value);

                if (!isValid || value < min || value > max)
                {
                    Console.WriteLine($"Please enter a valid number between {min} and {max}");
                    isValid = false;
                }
            } while (!isValid);

            return value;
        }
    }
}
