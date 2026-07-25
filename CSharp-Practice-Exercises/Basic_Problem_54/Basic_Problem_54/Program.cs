//Print the odd numbers from 1 to 100 

/*using System;

namespace Basic_Problem_54;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Odd numbers from 1 to 100. Print 1 numbers per line: ");
        for (int n  = 1; n < 100; n++)
        {
            if (n % 2 != 0)
            {
                Console.WriteLine(n);

            }

        }
    }
}*/

//Print the even numbers from 1 to 99

/*using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Even numbers from 1 to 100: ");
        for (int i = 1; i <= 100; i++)
        {
            if (i % 2 == 0)
            {
                Console.WriteLine(i);
            }
        }
    }

}*/

// multiplication of two arrays

/*using System;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        int[] array1 = { 2, 4, 6 };
        int[] array2 = { 3, 5, 9 };

        int[] result = new int[3];

        for(int i = 0; i < 3; i++)
        {
            result[i] = array1[i] * array2[i];
 
        }

        Console.WriteLine($"The multiplication of two arrays is: [{string.Join(",",result)}]");
    }
}*/

//Reverse the multiplication of two arrays

/*using System;
class Program
{
    static void Main(string[] args)
    {
        int[] array1 = { 2,4,6};
        int[] array2 = {3,5,7 };

        int[] result = new int[3];

        for(int i = 0; i <3; i++)
        {
            result[i] = array1[i] * array2[i];

        }
        Console.WriteLine($"The multiplication of two arrays is: [{string.Join(",", result)}]");

        Array.Reverse(result);

       
        Console.WriteLine($"The reversed multiplication is: [{string.Join(",",result)}]");
    }

    
}*/

// sum of array elements

using System;

class Program
{
    static void Main(string[] args)
    {
        int[] nums = { 1, 2, 3, 4, 5 };

        var sum = 0;

        for (var i = 0; i < nums.Length; i++)
        {
            sum += nums[i];
        }

        Console.WriteLine("Sum is: " + sum);
    }
}
