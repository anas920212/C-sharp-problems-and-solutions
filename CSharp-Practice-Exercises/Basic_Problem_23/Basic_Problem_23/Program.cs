//Series problem: 1+2+3+4+5+6=?
/*using System;
namespace Basic_Problem_23;
class Program
{
    static void Main(string[] args)
    {
        int sum = 0;
        for(int i = 1; i <= 6; i++)
        {
            sum  += i;
        }
        Console.WriteLine($"The sum of 1 + 2 + 3 + 4 + 5 + 6 is : { sum}");
    }
}*/


//series problem: 1+2+3+4+5+6+.....+ 20=?using System;
/*class Program
{
static void Main()
    {
        int n = 20;
        int sum = (n * (n + 1)) / 2;
        Console.WriteLine($"The sum of the first {n} natural numbers is: ", sum);
    }
}*/


//Series problem: 1+2+3+4+ ......+ N = ? 
/*using System;
Console.WriteLine("Enter a positive integer: ");
int n = int.Parse(Console.ReadLine());
int sum = 0;
for (int i = 1; i <= n; i++)
{
    sum += i;

}
Console.WriteLine(sum); */


// Find out the value of the series 1^2 + 2^2 + 3^2

/*using System;

class Program
{
    static void Main()
    {
        int n = 4;
        int sum = 0;

        for(int i = 1; i<=n; i++)
        {
            sum += i * i;
        }

        Console.WriteLine(sum);
    }
}*/

// FInd out the value of 1^2 + 2^2 + 3^2+ ......... + N^2

using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter a value for N: ");
        int N = int.Parse(Console.ReadLine());
        int sum = 0;
        for(int i = 1; i<= N; i++)
        {
            sum += i * i; 
        }

        Console.WriteLine(sum);
    }
}