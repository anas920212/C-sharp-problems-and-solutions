//array
/*using System;
namespace Basic_Problem_41;
class Program
{
    static void Main(string[] args)
    {
        int[] numbers = new int[3];

        for (int i = 0; i < numbers.Length; i++)
        {
            Console.WriteLine("Enter a number: ");
            numbers[i] = Convert.ToInt32(Console.ReadLine());
        }

        for (int i = 0; i < numbers.Length; i++)
        {
            Console.Write($"{numbers[i]}");
        }
        Console.WriteLine();
    }
}*/


//array sorting , reversing and clearing 

/*using System;
class Program
{
    static void Main(string[] args)
    {
        int[] numbers = new int[] { 1, 2, 0, 4, 2, 6,0,7, 8, 0,9 };

        Array.Sort(numbers);
        //Array.Reverse(numbers);
        foreach(int num in numbers)
        {
            Console.Write($"{num} ");
        }
    }
}*/

//array IndexOf()
/*using System;
class Program
{
    static void Main(string[] args)
    {
        int[] numbers = new int[] { 90,199,22,50,30};
        Console.WriteLine("Enter a number to search: ");
        int search = Convert.ToInt32(Console.ReadLine());

        int position = Array.IndexOf(numbers, search);

        if(position > -1)
        {
            Console.WriteLine($"The number {search} has been found at position {position}");
            
        }
        else
        {
            Console.WriteLine("The number has not been found! ");
        }

    }
}*/

//reversing the array 
/*using System;
class Program
{
    static void Main(string[] args)
    {
        int[] numbers = new int[] { 67, 98, 9, 45, 31};

        Array.Sort(numbers);
        Array.Reverse(numbers);
        for(int i = numbers.Length-1; i >= 0; i--)
        {
            Console.WriteLine(numbers[i]);
        }
        

         
    }
}*/


// reordering the given array elements in ascending and descending order

/*using System;
class  Program
{
    static void Main(string[] args)
    {
        int[] numbers = {67, 98, 4, 45, 31 };

        //Ascending order
        Array.Sort(numbers);
        Console.WriteLine("The ascending order of the array elements is: ");
        foreach(int n in numbers)
        {
            Console.Write(  n + " " );
        }
        Console.WriteLine("\n");
        //Descending order
        Array.Sort(numbers);
        Array.Reverse(numbers);

        Console.WriteLine("The descending order of the array elements is: ");
        foreach (int n in numbers)
        {
            Console.Write(n + " ");

        }
    }
}*/

//list related problems 

using System;
class Program
{
    static void Main(string[] args)
    {
        List<int> listNumbers = new List<int>();


        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine("Enter a number: ");
            listNumbers.Add(Convert.ToInt32(Console.ReadLine()));
        }

        for (int i = 0; i < listNumbers.Count; i++)
        {
            Console.WriteLine(listNumbers[i]);
        }

        listNumbers.RemoveAt(0);


        foreach (var item in listNumbers)
        {
            Console.WriteLine(item);
        }

        Console.ReadLine();
    }
}



