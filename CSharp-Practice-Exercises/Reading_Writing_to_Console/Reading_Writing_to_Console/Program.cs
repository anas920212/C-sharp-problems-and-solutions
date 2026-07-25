using System;

namespace Reading_Writing_to_Console
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Please enter your first name! ");

            string firstName = Console.ReadLine(); //taking input string as userName variable


            Console.WriteLine("Please enter your last name! ");
            string lastName = Console.ReadLine();
            
            Console.WriteLine("Hello  {0} {1}", firstName, lastName); //place holder syntax 

            //Console.WriteLine("Hello!  " + userName); //concatenate method

            //C# is case sensitive
            /* 2 ways to write in the console 
              - concatenation
               - place holder syntax (mostly preferred) */
        }
    }
}
