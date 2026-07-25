//write a program to make a calculator using a user-defined function 

using System;
namespace Calculator_1;
class Program
{
    static void Main(string[] args)
    {
        double num1, num2, result;
        char op;

        Console.WriteLine("Enter the first number: ");
        num1 = double.Parse(Console.ReadLine());

        Console.WriteLine("Enter the operator from +, -, *, / ");
        op = char.Parse(Console.ReadLine());

        Console.WriteLine("Enter the second number: ");
        num2 = double.Parse(Console.ReadLine());
        
        result = Calculate(num1, num2, op);

        Console.WriteLine($"Result: {result}");
    }

    static double Calculate(double num1, double num2, char op)
    {
        double result = 0;

        switch(op)
        {
            case '+':
                result = num1 + num2;
                break;

            case '-':
                result = num1 - num2;
                break;

            case '*':
                result = num1 * num2;
                break;

            case '/':
                result = num1 / num2;
                break;

            default:
                Console.WriteLine("Invalid operator! ");
                break;
        }

        return result;

    }
}

