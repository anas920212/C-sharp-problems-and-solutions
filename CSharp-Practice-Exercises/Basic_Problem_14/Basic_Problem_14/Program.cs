//write a program to print the day of the week using switch case 
/*using System;
namespace Basic_Problem_14;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter the day of the week (1-7): ");
        int dayofWeek = int.Parse(Console.ReadLine());

        switch(dayofWeek)
        {
            case 1:
                Console.WriteLine("Monday");
                break;
            case 2:
                Console.WriteLine("Tuesday");
                break;
            case 3:
                Console.WriteLine("Wednesday");
                break;
            case 4:
                Console.WriteLine("Thursday");
                break;
            case 5:
                Console.WriteLine("Friday");
                break;
            case 6:
                Console.WriteLine("Saturday");
                break;
            case 7:
                Console.WriteLine("Sunday");
                break;

            default:
                Console.WriteLine("Invalid input");
                break;
        }
    }
}
*/


//write a program to check whether an alphabet is a vowel or a consonant using switch case 

using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter an alphabet: ");
        char alphabet = Console.ReadLine().ToLower()[0];


        switch(alphabet)
        {
            case 'a':
            case 'e':
            case 'i':
            case 'o':
            case 'u':

                Console.WriteLine("This is a vowel ");
                break;
            default:
                Console.WriteLine("This is a consonant ");
                break;

        }
    }
}
