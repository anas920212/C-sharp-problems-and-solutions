//Function parameter
//return type function 
/*using System;
namespace Basic_Problem_45;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine(Add(50, 50));
    }

    static int Add(int a, int b)
    {
        return a + b;
    }
}*/


//Optional parameters

/*using System;
class Program
{
    static void Main(string[] args)
    {
        int result = Add(5);
        Console.WriteLine(result);
    }

    static int Add(int a, int b = default)
    {
        return a + b;
    }
}*/

//Named Parameter
/*using System;
class Program
{
    static void Main(string[] args)
    {
        string name = "Aba";
        int age = 23;
        string address = "1 Jonathangatan";

        PrintDetails(name, age, address);

    }

    static void PrintDetails(string name, int age, string address)
    {
        Console.WriteLine($"Name: {name}");
        Console.WriteLine($"Age: {age}");
        Console.WriteLine($"Address: {address}");
    }
}*/

//out parameters
using System;
class Program
{
    static void Main(string[] args)
    {
        int num = 0;
        num = test(num);
        Console.WriteLine(num);

        Console.ReadLine();
    }

    static  int test(int num)
    {
        return 5;
    }
}

