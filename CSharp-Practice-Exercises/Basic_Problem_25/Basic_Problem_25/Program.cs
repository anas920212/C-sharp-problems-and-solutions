//write a program to convert lowercase string to uppercase string and an uppercase string to lowercase string
/*using System;
namespace Basic_Problem_25;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter a word: ");
        string input = Console.ReadLine();

        string output = "";

        foreach(char c in input)
        {
            if(char.IsLower(c))
            {
                output += char.ToUpper(c);

            }
            else
            {
                output += char.ToLower(c);
            }
        }
        Console.WriteLine("Converted string: " + output);
    }
}*/

//write a program to remove the first occurance of a character from a string

/*using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter a string: ");
        string input = Console.ReadLine();

        Console.WriteLine("Enter the character to remove: ");
        char charToRemove = Console.ReadLine()[0];

        int index = input.IndexOf(charToRemove);
        if(index >= 0)
        {
            string output = input.Remove(index, 1);
            Console.WriteLine($"Result: {output}");
        }
        else
        {
            Console.WriteLine("Character not found.");
        }
    }
}*/


//write a program to reverse the order of input numbers

/*using System; // imports the System namsespace, which contains basic classes like console 
class Program // Defines a class named Program. 
{
    static void Main(string[] args) //This is the entry point of the program 
    {
        Console.WriteLine("Enter a number: "); // Writreline method which prints the message "Enter a number: " on the screen so the user knows what to do
        string input = Console.ReadLine(); // Reads the user's input from the keyboard as a string, stores it in the variable input 

        char[] digits = input.ToCharArray(); // converts string into a character array Ex: "1234" becomes {'1','2','3','4'}
        Array.Reverse(digits);   ///reverese the orders of the character in the array 
        string reversed = new string(digits); //converts the reversed character array back into string 
        Console.WriteLine(reversed); //print the reversed number to the screen 
    }
}*/

//write a program to remove all the repeated characters from an users input string 

using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Please enter your desired words! ");
        string inputString = Console.ReadLine();
        string resultString = "";

        foreach(char c in inputString)
        {
            if(resultString.IndexOf(c) == -1)
            {
                resultString += c;
            }
             
        }

        Console.WriteLine($"Input string: " + inputString);
        Console.WriteLine($"Result string: " + resultString);
    }
}



