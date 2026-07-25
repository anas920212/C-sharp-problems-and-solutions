//write a program to calculate the sum of two numbers using a user-defined function
/*using System;
namespace Basic_Problem_26;
class Program
{
    static int AddNumbers(int num1, int num2)
    {
        return num1 + num2;
        {
            
        }
    }
    static void Main(string[] args)
    {
        int num1 = 5;
        int num2 = 10;
        int sum = AddNumbers(num1, num2);
        Console.WriteLine("The sum of {0} and {1} is {2}", num1, num2, sum);
    }

}*/
//a method is a block of code which only runs when it is called

// write a program to calculate the sum of two numbers using an user-defined funtion
//input must be taken from user

/*using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter two numbers: ");
        double num1 = double.Parse(Console.ReadLine());
        double num2 = double.Parse(Console.ReadLine());

        double result = num1 + num2;

        Console.WriteLine("The sum of {0} and {1} is {2}", num1,num2, result);
    }
    static double Add(double num1, double num2)
    {
        return num1 + num2;
    }
}*/


//write a program to find a cube of any number using an user-defined function

using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter a number: ");
        int num = int.Parse(Console.ReadLine()!);
        int cubeValue = CubeOf(num); // Call method 
        Console.WriteLine($"The cube of {num} is {cubeValue}");

    }
    static int CubeOf(int x)
    {
        int cube = x * x * x;
        return cube;
    }
}
