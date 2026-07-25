/* Define and initialize two integers (num, length)
 * (7, 5) -> [7,14,21,28,35]
 * create int array with size length
 * loop through and insert the (loop counter x num) into the array
 * print the final array */

/*using System;
namespace Basic_Problem_43;
class Program
{
    static void Main(string[] args)
    {
        int num = 7;
        int length = 5;
        int[] result = new int[length];

        for(int i = 0; i < result.Length; i++)
        {
            result[i] = num * i;

        }
        foreach(var item in result)
        {
            Console.WriteLine($"{item}");
        }
    }
}*/

using System;
class Program
{
    static void Main(string[] args)
    {
        int[] numbers = { 1,2,3,4,5};
        /*for(int i =0; i < numbers.Length; i++)
        {
            Console.WriteLine(i);
        }*/
        foreach(int n in numbers)
        {
            Console.Write(n);
        }
    }
}

