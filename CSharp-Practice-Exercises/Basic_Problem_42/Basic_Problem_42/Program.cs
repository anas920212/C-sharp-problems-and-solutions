//Dictionary

/*using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Program
{
    static void Main(string[] args)
    {
        Dictionary<int, string> names = new Dictionary<int, string> { { 100, "Abbas" }, { 2, "Motin" }, { 3, "Khosru" } };

        for(int i = 0; i < names.Count; i++)
        {
            KeyValuePair<int, string> pair = names.ElementAt(i);
            Console.WriteLine($"{pair.Key} - {pair.Value}");
        }
        Console.WriteLine();

        foreach (KeyValuePair<int, string> item in names)
        {
            Console.WriteLine($"{item.Key} - {item.Value}");
        }
        Console.ReadLine();

    }
}*/


//Even/odd number split
/*
*Create two lists with integer and data type, one for even numbers, one for odd
*Loop from 0-20
    * if number is even, add even to the list
    * if number is odd, add to odd list 
*print even list
*print odd list */

using System;
class Program
{
    static void Main(string[] args)
    {
        List<int> even = new List<int>();
        List<int> odd = new List<int>();

        for(int i = 0; i <= 500; i++)
        {
            if(i % 2 == 0)
            {
                even.Add(i);
            }
            else
            {
                odd.Add(i);
            }
        }
        Console.WriteLine("Printing even numbers: ");
        foreach(var item in even)
        {
            Console.Write($"{item } ");
        }
        Console.WriteLine("");
        Console.WriteLine("Printing odd numbers: ");
        foreach(var item in odd)
        {
            Console.Write($"{item } ");
        }
        Console.ReadLine();
    }
}