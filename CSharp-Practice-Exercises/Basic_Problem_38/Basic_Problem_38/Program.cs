/*using System;
namespace Basic_Problem_38;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter a value between 1 to 7: ");
        int day = int.Parse(Console.ReadLine());

        if (day == 1)
        {
            Console.WriteLine("Monday");
        }
        else if (day == 2)
        {
            Console.WriteLine("Tuesday");

        }
        else if(day == 3)
        {
            Console.WriteLine("Wednesday");
        }
        else if(day == 4)
        {
            Console.WriteLine("Thursday");
        }
        else if (day == 5)
        {
            Console.WriteLine("Friday");
        }
        else if (day == 6)
        {
            Console.WriteLine("Saturday");
        }
        else if (day == 7)
        {
            Console.WriteLine("Sunday");
        }
        else
        {
            Console.WriteLine("Invalid day ");
        }
    }
}*/

/*using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter a valid day between 1 to 7: ");
        int day = int.Parse(Console.ReadLine());

        switch (day)
        {
            case 1:
                Console.WriteLine("Mon");
                break;
            case 2:
                Console.WriteLine("Tue");
                break;
            case 3:
                Console.WriteLine("Wed");
                break;
            case 4:
                Console.WriteLine("Thu");
                break;
            case 5:
                break;
                Console.WriteLine("Fri");
                break;
            case 6:
                Console.WriteLine("Sat");
                break;
            case 7:
                Console.WriteLine("Sun");
                break;
            default:
                Console.WriteLine("Invalid input!! ");
                break;
        }
    }
}*/

/*using System;
class Program
{
    static void Main(string[] args)
    {
        int i = 0;
        while (i < 10)

        {
            Console.WriteLine(i);
            i++;
        }
    }
}*/

// Fizz buzz game

/*using System;
class Program
{
    static void Main(string[] args)
    {
        for (int i = 0; i < 15; i++)
        {
            if (i % 3 == 0 && i % 5 == 0)
            {
                Console.WriteLine("FizzBuzz");
            }
            else if (i % 3 == 0)
            {
                Console.WriteLine("Fizz");
            }
            else if (i % 5 == 0)
            {
                Console.WriteLine("Buzz");
            }
            else
            {
                Console.WriteLine(i);
            }

        }
    }
}*/


/*using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Please input your text! ");
        string speech = Console.ReadLine();
        Console.WriteLine("Your wrote :" + speech);
        Console.WriteLine(2+6);
    }
}*/

/*using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter your name: ");
        string name = Console.ReadLine();

        if (name != string.Empty)
        {
            Console.WriteLine($"The name is {name}");
        }
        else
        {
            Console.WriteLine("Name is empty!");
        }
        Console.ReadLine();
    }
}*/


//Reverse the elements of a given array

// logic 1 
/*using System;
class Program
{
    static void Main(string[] args)
    {
        int[] nums = { 1, 2, 8 };

        Array.Reverse(nums);

        Console.WriteLine("Reversed arrays is: [" + string.Join(",", nums) + "]");
    }
}*/

//Reverse the elemenets of a given array

//logic -2

using System;
class Progam
{
    static void Main(string[] args)
    {
        int[] nums = { 1,2,8};
        int[] reversed = new int[nums.Length];

        for(int i = 0; i < nums.Length; i++)
        {
            reversed[i] = nums[nums.Length - 1 - i];
        }

        Console.WriteLine("Reversed array: [" + string.Join(",", reversed) + "]");

    }
}


