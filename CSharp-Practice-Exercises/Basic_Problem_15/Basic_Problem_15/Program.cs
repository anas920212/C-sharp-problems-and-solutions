//write a program to find the maximum between two numbers using switch case 
/*using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter the first number: ");
        int num1 = int.Parse(Console.ReadLine());

        Console.WriteLine("Enter the second number: ");
        int num2 = int.Parse(Console.ReadLine());

        switch(num1>num2)
        {
            case true:
                Console.WriteLine($"Maxmimum number is {num1}");
                break;

            default:
                Console.WriteLine($"Maxmimum number is {num2}");
                break;
        }
    }
}*/


//write a program to chcek whether a number is even or odd using switch case

/*using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter the number: ");
        int num = int.Parse(Console.ReadLine());

        switch(num%2)
        {
            case 0:
                Console.WriteLine("This is an even number ");
                break;
            default:
                Console.WriteLine("This is an odd number ");
                break;
        }
    }
}*/


//write a program to create a simple calculator using a switch case

/*using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter the first number: ");
        double num1 = double.Parse(Console.ReadLine());

        Console.WriteLine("Enter and operator from + - * / ");
        string op = Console.ReadLine();

        Console.WriteLine("Enter the second number: ");
        Double num2 = double.Parse(Console.ReadLine());

        double result = 0;

        switch(op)
        {
            case "+":
                result = num1 + num2;
                break;
            case "-":
                result = num1 - num2;
                break;
            case "*":
                result = num1 * num2;
                break;
            case "/":
                result = num1 / num2;
                break;
            default:
                Console.WriteLine("Invalid operator!! ");
                break;
        }

        Console.WriteLine($"Result is : {result}");
    }
}*/

//write a program that takes the integer number of a student and finds out the grade using a switch case statement
//following the grading system
// A = 90-100 B = 80-89 C = 70-79 D = 60-69 E = 50-59 F = 0-49

using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter the marks: ");
        int marks = int.Parse(Console.ReadLine());

        switch(marks/10)
        {
            case 10:
            case 9:
                Console.WriteLine("Grade: A ");
                break;
            case 8:
                Console.WriteLine("Grade: B ");
                break;
            case 7:
                Console.WriteLine("Grade: C ");
                break;
            case 6:
                Console.WriteLine("Grade: D ");
                break;
            case 5:
                Console.WriteLine("Grade: E ");
                break;
            default:
                Console.WriteLine("Fail ");
                break;
        }
    }
}


