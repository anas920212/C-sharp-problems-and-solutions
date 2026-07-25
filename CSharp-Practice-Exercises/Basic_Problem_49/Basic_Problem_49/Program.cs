//Exception Handling (try-catch technique)

/*using System;
namespace Basic_Problem_49;
class Program
{
    static void Main(string[] args)
    {
        try
        {
            Console.WriteLine("Enter a number: ");
            int num = Convert.ToInt32(Console.ReadLine());
            
        }

        catch (OverflowException)
        {
            Console.WriteLine("Please enter a number less than 2 billion!  ");
        }

        catch (FormatException)
        {
            Console.WriteLine("Please enter numbers only! ");
        }


        catch (Exception)
        {
            Console.WriteLine("Something has gone wrong! ");
        }

        Console.WriteLine("Good bye! ");
    }
}*/


/*using System;
class Program
{
    static void Main(string[] args)
    {
        try
        {
            Console.WriteLine("Enter a number: ");
            int num = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine(num);
        }

        catch(FormatException e)
        {
            Console.WriteLine($"Error: {e.Message}");
        }

        catch(Exception e)
        {
            Console.WriteLine($"Error: {e.Message}");
        }
    }
}*/

/*
 * create an int and try to convert any string to an int
 * notice the error, write a try...catch handler around it 
 * catch the error and output the error message
 * without changing the correct code
 * why is this bad situation and how can we know if its been converted?
 * create a custom try parse function 
 * find the real function and copy return type/params
 * read the tooltip it gives you, to give you ideas on what to do */

using System;
class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter a nunmber: ");
        if (TryParse(Console.ReadLine(), out int result))
        {
            Console.WriteLine("Yey " + result);
        }
        else
        {
            Console.WriteLine("oh no!");
        }

        static bool TryParse(string input, out int result)
        {
            result = -1;

            try
            {
                result = Convert.ToInt32(input);
                return true;

            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}


