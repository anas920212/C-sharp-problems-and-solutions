//write a program to check whether the year is leap year or not


/*using System;
namespace Basic_Problem_11;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Please enter the year: ");
        int year = Convert.ToInt32(Console.ReadLine());

        if((year % 4 == 0 && year % 100 != 0) || year % 400 == 0)
        {
            Console.WriteLine(year + "  is a leap year ");

        }
        else
        {
            Console.WriteLine( year + "  is not a leap year");
        }
                
    }
}*/


//write a program to check whether the character is an alphabet or not \



/*using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter an alphabet ");
        char alphabet = Console.ReadLine().ToLower()[0];

        if (alphabet == 'a' || alphabet == 'e' || alphabet == 'i' || alphabet == 'o' || alphabet == 'u')
        {
            Console.WriteLine("The alphabet is a vowel ");
        }
        else if(alphabet >= 'a' && alphabet <= 'z' || alphabet >= 'A' && alphabet >= 'Z')
        {
            Console.WriteLine("The alphabet is a constant ");
        }
        
        else
        {
            Console.WriteLine("Invalid input ");
        }
    }
    
}*/


//write a program to check whether the input is a uppercase or lowercase character


using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter a character:  ");
        char  ch = Convert.ToChar(Console.ReadLine());

        if (ch >= 'a' && ch <= 'z')
        {
            Console.WriteLine($"{0} is a lowercase alphabet", ch);
        }
        else if (ch >= 'A' && ch <= 'Z')
        {
            Console.WriteLine($"{0} is an uppercase alphabet", ch );
        }
        else
        {
            Console.WriteLine($"{0} is not an alphabet ", ch);
        }
    }
}

