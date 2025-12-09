using System;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace UserInput
{
    public class Input
    {
        public static int GetNumber()
        {
            int number;
            while (!int.TryParse(Console.ReadLine(), out number) || number < 1 || number > 100)
            {
                Console.WriteLine("invalid input, please enter a number betwin 1 and 1000");
            }
            return number;
        }
    }
}