//Write a program to find the length of a string

/*using System;
namespace Basic_Problem_24;
class Program
{
    static void Main(string[] args)
    {
        string str = "Hello, World!";
        int length = str.Length;
        Console.WriteLine($"The length of the string \"{str}\" is: {length}");
    }
}*/

//write a program to concatenate two strings

/*using System;
class Program
{
    static void Main(string[] args)
    {
        string str1 = "Hello";
        string str2 = string.Concat(str1);

        Console.WriteLine(str1);
        Console.WriteLine(str2);
    }
}*/

//write a program to compare two strings
/*using System;
class Program
{
    static void Main(string[] args)
    {
        string str1 = "Hello";
        string str2 = "Hello";
        int result = string.Compare(str1, str2);

        if(result == 0)
        {
            Console.WriteLine("The both strings are equal ");
        }
        else if (result > 0)
        {
            Console.WriteLine("The first string is greater ");
        }
        else
        {
            Console.WriteLine("The second string is greater ");
        }
    }
}*/

//write a program to find the total number of alphabets, digits or special characters in a string

/*using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter a string: ");
        string input = Console.ReadLine();

        int alphaCount = 0;
        int digitCount = 0;
        int specialCount = 0;

        foreach(char c in input)
        {
            if (char.IsLetter(c))
            {
                alphaCount++;
            }
            else if(char.IsDigit(c))
            {
                digitCount++;
            }
            else
            {
                specialCount++;
            }
        }
        Console.WriteLine("Number of alphabets: " + alphaCount);

        Console.WriteLine("Number of digits: " + digitCount);

        Console.WriteLine("Number of special characters: " + specialCount);
    }
    
}*/

//write a program to reverse the order of words in a given string

/*using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Eneter a string: ");
        string inputString = Console.ReadLine();

        string[] words = inputString.Split(' ');
        Array.Reverse(words);

        Console.WriteLine("Reversed string: " + string.Join(' ', words));


    }
}*/

//write a program to reverse the order of letters in a given string

/*using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter a word: ");
        string yourWord = Console.ReadLine();

        char[] chars = yourWord.ToCharArray(); //TocharArray()-Converts the string into a character array 
        Array.Reverse(chars); //reverses the order of the character 
        string reversedWord = new string(chars); //new string(chars) - create a new string from the reversed character 

        Console.WriteLine($"Reversed word: {reversedWord}");
    }
}*/

//write a program to reverse the order of int numbers 
using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter a number: ");
        string input = Console.ReadLine();

        char[] digits = input.ToCharArray();
        Array.Reverse(digits);
        string reversed = new string(digits);

        Console.WriteLine($"Reversed number: {reversed}");
    }
}
