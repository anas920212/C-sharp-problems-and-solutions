//Multiplication of two arrays 

/*using System;

namespace Basic_Problem_53;
class Program
{
    static void Main(string[] args)
    {
        int[] first_array = { 1, 3, -5, 4};
        int[] second_array = { 1, 4, -5, -2};

        Console.WriteLine("\nArray1: [{0}]", string.Join(",", first_array));

        Console.WriteLine("\nArray2: [{0}]", string.Join(",", second_array));

        Console.WriteLine("\n Multiplication result of corresponding elements of two arrays: ");

        for (int i = 0; i < first_array.Length; i++)
        {
            Console.WriteLine(first_array[i] * second_array[i] + " ");
        }
    }
}*/

//Check if a given positive number is multiple of 3 or multiple of 7
/*
using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Input first integer: ");

        int x = Convert.ToInt32(Console.ReadLine());

        if(x>0)
        {
            Console.WriteLine(x % 3 == 0 || x % 7 == 0);
        }
    }
}*/

//Check two given numbers where one is less than 100 and other is greater than 200

/*using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Input a first number (< 100): ");
        int first_number = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Input a second number (>200): ");
        int second_number = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine(first_number<100 && second_number> 200);
    }
}*/

//Find out the largest and lowest values from three integer values

/*using System;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Input three integers: ");
        int x = Convert.ToInt32(Console.ReadLine());
        int y = Convert.ToInt32(Console.ReadLine());
        int z = Convert.ToInt32(Console.ReadLine());

        int[] numbers = { x,y,z};

        Console.WriteLine("Largest: " + numbers.Max());
        Console.WriteLine("Lowest: " + numbers.Min());
    } 
}*/


//Compute the sum of all elements of an array of integers

/*using System;
class Program
{
    static void Main(string[] args)
    {
        int[] nums = { 1, 2, 3, 4, 5 };
        int sum = 0;

        for(var i = 0; i < nums.Length; i++)
        {
            sum += nums[i];
        }

        Console.WriteLine("Sum of array elements is: " + sum);
    }
}*/

//Check if a given string is a palindrome or not

using System;

public class Example
{
    public static bool CheckPalindrome(string inputString)
    {
        char[] c = inputString.ToCharArray();

        Array.Reverse(c);

        return new string(c).Equals(inputString);
    }

    public static void Main(string[] args)
    {
        Console.WriteLine(CheckPalindrome("aaa"));
        Console.WriteLine(CheckPalindrome("Anas"));
        Console.WriteLine(CheckPalindrome("Madam"));
        Console.WriteLine(CheckPalindrome("1234321"));
    }
}

