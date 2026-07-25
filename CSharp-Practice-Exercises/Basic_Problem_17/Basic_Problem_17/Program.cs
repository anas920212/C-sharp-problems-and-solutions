//write an infinite loop that never ends. Condition is always true 

/*using System;

namespace Basic_Problem_17;

class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}*/


//write a program to print even numbers upto N

/*using System;
class Program
{
    static void Main(string[] args )
    {
        int N = 10;
        for (int i=0; i <= N; i++)
        {
            if (i % 2 == 0)
            {
                Console.WriteLine(i);
            }
        }
    }
}*/

//write a program to print the odd numbers upto N 

/*using System;

class Program
{
    static void Main(string[] args)
    {
        int N = 10;
        for(int i =0; i<= N; i++)
        {
            if(i%2 != 0)
            {
                Console.WriteLine(i);
            }
        }
    }
}*/

// write a program to find the sum of all natural nunbers betweem 1 to n

/*using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter a positive integer: ");
        int n = int.Parse(Console.ReadLine());
        int sum = 0;
        for (int i=1; i<= n; i++)
        {
            sum += i;
        }
        Console.WriteLine($"The sum of all natural numbers between 1 to {n}: is {sum}");
    }
}*/

//write a program to find the sum of all even numbers between 1 to n

/*using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter a positive integer: ");
        int n = int.Parse(Console.ReadLine());

        int sum = 0;

        for (int i=2; i<=n; i+=2)
        {
            sum += i;
        }
        Console.WriteLine($"The sum of all even integer numbers between 1 to {n} is {sum}");
    }
}*/

//write a program to find the sum of all odd numbers between 1 to n

/*using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter a positive integer: ");
        int n = int.Parse(Console.ReadLine());

        int sum = 0;

        for(int i=1; i<=n; i++)
            
        {
            if (i %2 != 0)
            {
                sum += i;
            }
        }
        Console.WriteLine($"The sum of all the odd numbers between 1 to {n} is: {sum}");
        
    }
}*/


//write a program to print all the natural numbers in reverse order (from n to 1)

/*using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter a positive integer: ");
        int n = int.Parse(Console.ReadLine());

        for(int i = n; i >= 1; i--)
        {
            Console.WriteLine(i);
        }
    }
}*/

// write a program to print those number from 1 to 100 which are divided by 7

/*using System;

class Program
{
    static void Main(string[] args)
    {

        Console.WriteLine("Enter a positive integer: ");
        int n = int.Parse(Console.ReadLine());


        for(int i = 1; i <= n; i++)
        {
            if(i % 7 == 0)
            {
                Console.WriteLine(i);
            }
        }
    }
} */


// write a program to enter a number and print its reverse.

using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter a number: ");
        int num = int.Parse(Console.ReadLine());

        int reversed = 0;
        while(num != 0)
        {
            int remainder = num % 10;
            reversed = reversed * 10 + remainder;
            num /= 10;

        }
        Console.WriteLine($"The reverse of the number is: {reversed}");
    }
}
