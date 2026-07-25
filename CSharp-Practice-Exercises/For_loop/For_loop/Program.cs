using System;

namespace For_loop
{
    class Program
    {
        static void Main(string[] args)
        {
            int  i = 7; // Moved the declaration of i inside the Main method

            for (int j = 0; j < 6; j++) // Changed the loop variable name from i to j
            {
                Console.WriteLine(j); // Changed the variable inside the loop to j
            }
        }
    }
}