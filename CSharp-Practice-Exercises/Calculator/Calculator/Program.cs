using System;

namespace Calculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("My first calculator");

            Console.WriteLine("Enter the first number ");
            int FirstNumber = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter an operator from + - / * ");

            char Operator = Convert.ToChar(Console.ReadLine());

            Console.WriteLine("Enter the second number ");
            int SecondNumber = Convert.ToInt32(Console.ReadLine());

            if (Operator == '+')
            {
                Console.WriteLine("The result is " +(FirstNumber + SecondNumber));
            }
            else if (Operator == '-')
            {
                Console.WriteLine("The result is " +(FirstNumber - SecondNumber));
            }
            else if (Operator == '*')
            {
                Console.WriteLine("The result is " +(FirstNumber * SecondNumber));
            }
            else if (Operator == '/')
            {
                Console.WriteLine("The result is " +(FirstNumber / SecondNumber));
            }
            else
            {
                Console.WriteLine("Invalid operator ");
            }
        }
    }
}

