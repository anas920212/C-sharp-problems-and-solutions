//write a program to display the pattern like a right triangle with a number like
/*// 1
// 12
// 123
// 1234 
using System;
namespace Basic_Problem_22;

class Program
{
    static void Main(string[] args)
    {
        for(int i = 1; i <= 4; i++)
        {
            for(int j = 1; j <= i; j++)
            {
                Console.WriteLine(j + " ");
            }
            Console.WriteLine();

        }
    }
}*/


//write a program to ptint he Pyramid star pattern

using System;

class Program
{
    static void Main(string[] args)
    {
        int i, j, k, n;

        Console.WriteLine("Enter the number of rows: ");
        n = int.Parse(Console.ReadLine());

        for(i=1; i<=n; i++)
        {
            for(j=1; j<=n; j++)
            {
                Console.WriteLine(" ");
            }
            for(k=1;k <=2; k++)
            {
                Console.WriteLine("*");
            }
            Console.WriteLine();
        }
    }
}

