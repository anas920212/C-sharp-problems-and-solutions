using System;

namespace Switch_Statement
{
    class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Please enter a number ");
            int UserNumber = int.Parse(Console.ReadLine());



            //if-else statement 
            /*if (UserNumber == 10)
            {
                Console.WriteLine("Your number is 10");
            }
            else if (UserNumber ==20)
            {
                Console.WriteLine("Your number is 20");
            }
            else if (UserNumber == 30)
            {
                Console.WriteLine("Your number is 30");
            }
            else
            {
                Console.WriteLine("Your number is not 10, 20 or 30");
            }*/

            //Switch statement

            switch(UserNumber)
            {
                case 10:
                    //Console.WriteLine("Your number is 10");
                    //break;
                case 20:
                    //Console.WriteLine("Your number is 20");
                    //break;
                case 30:
                    Console.WriteLine("Your number is {0}", UserNumber);
                    break;
                default:
                    Console.WriteLine("Your number is not 10, 20 or 30");
                    break;

            }
        }
    }
}
