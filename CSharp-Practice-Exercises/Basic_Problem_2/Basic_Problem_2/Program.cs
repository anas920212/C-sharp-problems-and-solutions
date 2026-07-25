//Write a program to enter two numbers and perform all the arithmetic operations

using System;

class Program
{
    static void Main (string[]args)
    {
        Console.WriteLine("Enter your first number ");
        int num1 = int.Parse(Console.ReadLine());
        Console.WriteLine("Enter your second number ");
        int num2 = int.Parse(Console.ReadLine());

        int summation = num1 + num2;
        int subtraction = num1 - num2;
        int multiplication = num1 * num2;
        int division = num1 / num2;
        int remainder = num1 % num2;

        Console.WriteLine($"Sum: {summation}");
        Console.WriteLine($"Sub: {subtraction}");
        Console.WriteLine($"Mul: {multiplication}");
        Console.WriteLine($"Div: {division}");
        Console.WriteLine($"Remainder: {remainder}");

    }
}