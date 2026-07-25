/*using System;
namespace Basic_Problem_4;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter the principal amount (P): ");
        double principal = double.Parse(Console.ReadLine());

        Console.WriteLine("Enter the time period in years (T): ");
        double time = double.Parse(Console.ReadLine());

        Console.WriteLine("Enter the rate of interest (R) : ");
        double rate = double.Parse(Console.ReadLine());

        double simpleInterest = (principal * rate * time) / 100;

        Console.WriteLine($"Simple Interest = {simpleInterest}");
    }
}*/

//write a program to enter principal, rate, time and calculate compound interest

using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter the principal amount (P): ");
        double principal = double.Parse(Console.ReadLine());

        Console.WriteLine("Enter the time period in years (T) :");
        double time = double.Parse(Console.ReadLine());

        Console.WriteLine("Enter the rate of interest (R) :" );
        double rate = double.Parse(Console.ReadLine());

        double compoundInterest = principal* Math.Pow((1 + (rate / 100)), time -principal);

        Console.WriteLine($"Compound Interest = {compoundInterest}");

    }
}

