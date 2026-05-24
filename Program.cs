using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num1;
            int num2;
            string answer;

            Console.WriteLine("hello,welcome to the Calculator!");

            Console.WriteLine("Please enter your first number.");
            num1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Please enter your second number.");
            num2 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("What type of operation you would like to do?");
            Console.WriteLine("Please enter a for addition, s for subtraction, m for multiplication or d for division.");
            answer = Console.ReadLine();

            if(answer == "a")
            {
                Console.WriteLine("The answer is " + (num1 + num2));
            }
            else if (answer == "s")
            {
                Console.WriteLine("The answer is " + (num1 - num2));
            }
            else if (answer == "m")
            {
                Console.WriteLine("The answer is " + (num1 * num2));
            }
            else if (answer == "d")
            {
                Console.WriteLine("The answer is " + (num1 / num2));
            }

            Console.ReadKey();


        }
    }
}
