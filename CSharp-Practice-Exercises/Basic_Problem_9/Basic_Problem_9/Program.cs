//write a program to find the maximum between two numbers 

/*namespace Basic_Problem_9;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter the frst number: ");
        int num1 = int.Parse(Console.ReadLine());

        Console.WriteLine("Enter the second number: ");
        int num2 = int.Parse(Console.ReadLine());

        int max = num1 > num2 ? num1 : num2;

        //for finding the maximum among three numbers

        //int max = num1 > num2 ? (num1 > num3 ? num1 : num3) : (num2 > num3 ? num2: num3)

        Console.WriteLine($"The maximum number between {num1} and {num2} is {max}");
    }
}*/

//write a program to checck whether the number is even or odd

using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter a number: ");
        int num = int.Parse(Console.ReadLine());

        if (num % 2 == 0)
        {
            Console.WriteLine("The numner is even ");
        }
        else
        {
            Console.WriteLine("The number is odd ");
        }
    }
}

