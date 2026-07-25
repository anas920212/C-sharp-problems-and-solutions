//write a program to find the power of any number x^y

/*using System;
namespace Basic_Problem_8;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Ente the base number: ");
        double baseNumber = double.Parse(Console.ReadLine());

        Console.WriteLine("Enter the exponent: ");
        int exponent = int.Parse(Console.ReadLine());

        double result = Math.Pow(baseNumber, exponent);

        Console.WriteLine($"{baseNumber} raised to the power of {exponent} is {result}");
    }
}*/


//write a program to enter any number and calculate its square root

using System;
class Program
{
    static void Main (string[] args)
    {
        Console.WriteLine("Enter a number: ");
        double number = double.Parse(Console.ReadLine());

        double result = Math.Sqrt(number);
        Console.WriteLine($"The square root of the {number} is {result}");

    }
}

