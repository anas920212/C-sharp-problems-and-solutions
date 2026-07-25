/* 
 * Create and initialise int array of numbers
 * create function SumOfNumbers with int return type
 * int array param
 * function should return sum of all numbers
 * call in main and output the total
 * extra:check array length 
    *return -1 if the array is empty
    *check return in main and output message
    *do we need to return -1, how else can we make this*/


using System;

namespace Basic_Problem_48
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = new int[] { 0, 1, 2, 3,4, 5 } ;

            int result = SumOfNumbers(numbers);

            if (result > -1)
            {
                Console.WriteLine($"The total is : {result}");
            }
            else
            {
                Console.WriteLine("You can not add up an empty array! ");
            }
            if(SumOfNumbers(numbers, out int total))
            {
                Console.WriteLine($"The total is {total}");
            }
            else
            {
                Console.WriteLine("You can not add up an empty array! ");
            }
        }

        static int SumOfNumbers(int[] numbers)
        {

            if (numbers.Length > 0)
            {
                int total = 0;

                foreach (var item in numbers)
                {
                    total += item;
                }

                return total;
            }

            else
            {
                return -1;
            }

        }
        static bool SumOfNumbers(int[] numbers, out int total)
        {
            total = 0;

            if (numbers.Length > 0)
            {


                foreach (var item in numbers)
                {
                    total += item;
                }

                return true;
            }

            else
            {
                return false;
            }
        }
    }
}
