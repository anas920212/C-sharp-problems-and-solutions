/*using System;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static void Main(string[] args)
    {
        string message = "C# is awesome! ";

        for (int i = 0; i < message.Length; i++)
        {
            Console.Write(message[i]);
            Thread.Sleep(450);
            
        }
        Console.WriteLine(message.Contains("p"));
    }
}*/

//write a program to reverse the text that is taken as user input 
using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter your text: ");
        string message = Console.ReadLine();

        Console.Write("\n Your original text: ");
        for (int i = 0; i < message.Length; i++)
        {
            Console.Write(message[i]);
        }

        Console.Write("\n The reverese text: ");
        for (int i = message.Length- 1; i >= 0; i--)
        {
            Console.Write(message[i]);
        }
    }
    
}
