//Take a positive number and return the nth odd number

/*using System;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("1st odd number: " + test(1));
        Console.WriteLine("2nd odd number: " + test(2));
        Console.WriteLine("10th odd number: " + test(10));
        Console.WriteLine("99th odd number: " + test(99));
    }

    public static int test(int n)
    {
        return n * 2 - 1;
    }
}*/

//Remove all vowels from a given string

/*using System;
using System.Text.RegularExpressions;

class Program
{
    static void Main(string[] args)
    {
        string text;

        text = "Python";
        Console.WriteLine("Original string: " + text);
        Console.WriteLine("After removing all the vowels from the given string: " + test(text));

        text = "Anas Mahdi";
        Console.WriteLine("Original string: " + text);
        Console.WriteLine("After removing all the vowels from the given string: " + test(text));

    }

    public static string test(string text)
    {
        return Regex.Replace(text, "[aeiouAEIOU]", "");
    }
}*/


//Create an identity matrix

/*using System;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Input a number: ");
        int n = Convert.ToInt32(Console.ReadLine());

        var M = Enumerable.Range(0, n).Select(i => Enumerable.Repeat(0, n).Select((z, j) => j == i ? 1 : 0).ToList()).ToList();

        foreach(var row in M)
        {
            foreach(var element in row)
            {
                Console.Write(" " + element);
            }
            Console.WriteLine();
        }
        
    }
}*/

//Calculate the area of a circle

/*using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter radius: ");

        double radius = Convert.ToInt32(Console.ReadLine());
        double area = Math.PI * radius * radius;

        Console.WriteLine("The area of the circle is " + area);
    }
}*/

// Reverse the list of Cities using Linq

using System;
using System.Linq;
using System.Collections.Generic;

class geek
{
    static void Main(string[] args)
    {
        List<string> cities = new List<string> { "pune", "hyderabad", "mumbai", "bangalore"};
        cities.Reverse();

        Console.WriteLine("The reversed list = ");
        Console.Write("[");
        foreach(var city in cities)
        {
            Console.Write(city + " ");
        }
        Console.Write("]");
    }
}