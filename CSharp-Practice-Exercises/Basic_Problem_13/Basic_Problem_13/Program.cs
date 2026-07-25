//write a program to read four values a,b,c, and d from the terminal
//evaluate the value of [(a+b)-(c-d)] and print the result if (c-d) is not equal to zero

/*using System;
namespace Basic_Problem_13;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter the value of a: ");
        int a = int.Parse(Console.ReadLine());

        Console.WriteLine("Enter then value of b: ");
        int b = int.Parse(Console.ReadLine());

        Console.WriteLine("Enter the value of c: ");
        int c = int.Parse(Console.ReadLine());

        Console.WriteLine("Enter the value of d: ");
        int d = int.Parse(Console.ReadLine());

        int result = a + b - c + d;

        if (c - d != 0)
        {
            Console.WriteLine($"Result is: {result}");

        }
        else
        {
            Console.WriteLine($"Error: divided by zero.  ");
        }
    }
}*/


//write a program to input electricity unit charges and calculate the total electricity
//bill according to the given condition
// For the first 50 units Tk 0.50/unit
// For the next 100 units Tk 0.75/unit
// For the next 150 units Tk 1.00/unit
// For the next 200 units Tk 2.00/unit
//an additional 20% surcharge is added to the total bill 
using System;

class Program
{
    static void Main(string[] args)
    {
        double totalBill, units, surcharge;
        Console.WriteLine("Enter the total elecritcity consumed in kwh") ;
        units = double.Parse(Console.ReadLine());

        if(units <= 50)
        {
            totalBill = units * 0.50;

        }
        else if(units <= 150)
        {
            totalBill = 25 + (units - 50) * 0.75;
        }
        else if(units <= 300)
        {
            totalBill = 25 + (units - 150) * 1.00;
        }
        else if(units <= 500)
        {
            totalBill = 100 + (units - 250) * 1.50;
        }
        else
        {
            totalBill = 220 + (units - 250) * 2.00;
        }

        surcharge = totalBill * 0.20;
        totalBill += surcharge;

        Console.WriteLine($"Electricity bill: BDT.  {totalBill:F2}");
                    
    }
}

