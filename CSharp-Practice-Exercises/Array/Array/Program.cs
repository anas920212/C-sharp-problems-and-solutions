/*using System;

class Program
{
    static void Main()
    {
        // Declare and initialize an array of integers
        int[] numbers = { 1, 2, 3, 4, 5 };

        // Print the elements of the array
        Console.WriteLine("Array Elements:");
        foreach (int number in numbers)
        {
            Console.WriteLine(number);
        }
    }
}*/


// Printing all the elements of an array using foreach loop

/*using System;

class Program
{
    static void Main(string[] args)
    {
        string[] myName = { "anas", "mahdi", "anonno"};
        foreach(string i in myName)
        {
            Console.WriteLine(i);
        }
    }
         
}*/

// sorting arrays

using System;
class Program
{
    static void Main(string[] args)
    {
        string[] myName = { "kalam", "abdul", "zohrani" };
        Array.Sort(myName);

        foreach(string i in myName)
        {
            Console.WriteLine(i);

        }
    }
}


