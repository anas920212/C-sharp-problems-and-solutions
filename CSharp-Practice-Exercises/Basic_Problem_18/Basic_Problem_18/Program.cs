//write a program to calculate the factorial of a number 

/*using System;

namespace Basic_Problem_18;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter a number: ");
        int n = int.Parse(Console.ReadLine());

        int factorial = 1;
        for(int i = 1; i <= n; i++)
        {
            factorial *= i;

        }
        Console.WriteLine("Factorial of {0} is {1}", n, factorial);
    }
}*/

//write a program to priint the Fibonacci series upto n terms

using System;

class Program
{
    static void Main(string[] args)
    {
        int n = 10;
        int first = 0;
        int second = 1;
        int next;

        Console.WriteLine(first + "" + second + "");

        for(int i = 1; i <= n; i++)
        {
            next = first + second;
            Console.WriteLine(next + "");
            first = second;
            second = next;
        }
    }
}




