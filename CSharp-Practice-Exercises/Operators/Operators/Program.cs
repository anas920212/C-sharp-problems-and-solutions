using System;

namespace Operators
{
    class Program
    {
        static void Main(string[] args)
        {
            //int a = 10;
            //int b = 3;
            //int Result = a % b;
            //Console.WriteLine("The Result is = {0}", Result);
            //int Number1 = 10;
            //int Number2 = 21;
            //if (Number1 == 11 || Number2 == 20)
            //{
            //  Console.WriteLine("Hello");
            //}
            //else
            //  Console.WriteLine("Wrong number");


            //int Number = 8;
            //bool IsNumber10;

            //if(Number == 10)
            //{

            //IsNumber10 = true;
            //}
            //else
            //{
            //  IsNumber10 = false;
            //}

            // Ternary operator
            int Number = 15;
            bool IsNumber10 = Number == 10 ? true : false;

            Console.WriteLine("Number == 10 is {0}", IsNumber10);
        }
    }
}
