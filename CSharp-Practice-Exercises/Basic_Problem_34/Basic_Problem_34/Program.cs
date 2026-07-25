//write a program using a for loop that prints the following seris 1 2 4 8 16 32 64 128....nth iteration 

/*using System;
namespace Basic_Problem_34;
class Program
{
    static void Main(string[] args)
    {
        double result;
        Console.WriteLine("Enter some value: ");
        int value = int.Parse(Console.ReadLine());
        Console.WriteLine("The series is: ");

        for (int i = 0; i <= value; i++)
        {
            result = Math.Pow(2, i);
            Console.WriteLine(result);
            Console.WriteLine(" ");
        }
    }
}*/

//write a program using a loop that prints the following outputs: 1 22 333 4444 55555 666666....nth iteration

/*using System;

class Program
{
    static void Main(string[] args)
    {
        //int value;
        Console.WriteLine("Enter a value: ");
        int value = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("\n");

        for (int i = 1; i <= value; i++)
        {
            for (int j = 1; j <= i; j++)
            {
                Console.Write(i);
            }
            Console.WriteLine();
        }
    }
}*/

//write a program to print the finbonacci series upto n terms

/*using System;

class Program
{
    static void Main(string[] args)
    {
        int next;
        int first = 0;
        int second = 1;

        Console.WriteLine("ENter the number of terms of Fibonacci series you want: ");
        int num = Convert.ToInt32(Console.ReadLine());
        for (int i = 0; i < num; i++)
        {
            next = first + second;
            Console.WriteLine(next + "");
            first = second;
            second = next;
        }
    }
}*/

// write a program to produce the following output
//1
//23
//456
//78910

/*using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
class Program
{
    static void Main(string[] args)
    {
        int space = 30;
        int num = 1;

        for(int i =1; i < 5 ; i++)
        {
            for(int j = 1; j <= space; j++)
            {
                Console.WriteLine(" ");
            }
            space =- 2;
            for (int k = 1; k <= i; k++)
            {
                Console.WriteLine(num + "");
                num++;
            }
            Console.WriteLine();
                
        }
    }
}*/

//post increment operator in C#

/*using System;

class Program
{
    static void Main(string[] args)
    {
        int i = 5;
        Console.WriteLine(i++);
    }
}*/

//pre increment operator in C#

/*using System;
class Program
{
    static void Main(string[] args)
    {
        int i = 5;
        Console.WriteLine(++i);
    }
}*/





