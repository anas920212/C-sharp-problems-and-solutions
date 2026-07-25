//write a program to check whether a number is taken as an input from user is positive, negative or zero 

/*namespace Basic_Problem_10;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter a number: ");
        int num = int.Parse(Console.ReadLine());

        if (num > 0)
        {
            Console.WriteLine("THe number is positive. ");

        }
        else if (num < 0)
        {
            Console.WriteLine("The numbe is negative. ");
        }

        else
        {
            Console.WriteLine("The number is zero. ");
        }
        
    }
}*/

//write a program to check whether a number is divided by 5 or 11 or not

using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter a number: ");
        int num = int.Parse(Console.ReadLine());

        if(num % 5 == 0)
        {
            Console.WriteLine("The number is divided by 5 ");
        }

        else if (num % 11 == 0)
        {
            Console.WriteLine("The number is divided by 11 ");
        }

        else
        {
            Console.WriteLine("The number is nor divided by 5 nor 11 ");
        }

       
       
    }
}


//Same program with [and (&&) or(||)] operator

/*using System;

class Program
{
    static void Main(string[] arges)
    {
        Console.WriteLine("Enter a number: ");
        int num = int.Parse(Console.ReadLine());

        if (num % 5 == 0 || num % 11 == 0)
        {
            Console.WriteLine($"The number {num} is divided by 5 or 11 ");
        }
        else
        {
            Console.WriteLine($"The number {num} is nor divided by 5 neither 11 ");
        }
    }
}*/
