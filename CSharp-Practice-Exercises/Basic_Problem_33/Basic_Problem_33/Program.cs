//write a program using a switch statement that takes one value from the user and asks about the type of
//conversion and then performs a conversion depending on the type of conversion.if the user enters:
// I -> convert from inches to centimeter
// G -> converts from gallons to liters
// M -> convert from mile to kilometer
// P -> convert from pound to kilogram

/*using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basic_Problem_33;
class Problem5
{
    static void Main(string[] args)
    {
      
        int value;
        char choice;
        double centimeter, liters, kilometer, kilogram;
        Console.WriteLine("Enter a digit value: ");
        value = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Press any of the given choices: \n  I-->C. Convert from inches to centimeter \n  G-->L. Convert from gallons to liters \n  M-->KM.Convert from miles to kilometer \n P-->KG. Convert from pound to kilogram ");
        choice = Convert.ToChar(Console.ReadLine());

        switch(choice)
        {
            case 'I':
                centimeter = value / 0.3937;
                Console.WriteLine("Centimeters:" + centimeter);
                break;
            case 'i':
                centimeter = value / 0.3937;
                Console.WriteLine("Centimeters" + centimeter);
                break;
            case 'G':
                liters = value * 3.78;
                Console.WriteLine("Liters: " + liters);
                break;
            case 'g':
                liters = value * 3.78;
                Console.WriteLine("Liters :" + liters);
                    break;
            case 'P':
                kilogram = value * 0.453;
                Console.WriteLine("Kilograms: " + kilogram);
                break;
            case 'p':
                kilogram = value * 0.453;
                Console.WriteLine("Kilograms: " + kilogram);
                break;
            default:
                Console.WriteLine("You have entered an invalid choice, please enter a valid choice! ");
                break;
        }
        Console.ReadKey();
   

        
    }
}*/

//In a company, worker efficiency is determined on the basis of the time required for a worker to complete a specific job.
//If the time taken by the worker is between 2 - 3 hours, then the worker is said to be highly efficient. If the time required
//by the worker is 3 - 4 hours, then the worker is ordered to increase their speed. If the time taken is 4 - 5 hours then the worker
//is given training to improve his speed and if the time taken by the worker is more than 5 hours then the worker must leave the company. If the time taken by the worker is input through the keyboard then find the efficiency of the worker.

/*using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("ENter time required for a worker to complete a particular task in hours");
        int time = Convert.ToInt32(Console.ReadLine());

        if(time >= 2 && time >= 3)
        {
            Console.WriteLine("Worker is highly efficient! ");
        }
        if(time >= 3 && time >= 4)
        {
            Console.WriteLine("Worker should improve his speed");
        }
        if(time >= 4 && time >= 5)
        {
            Console.WriteLine("Worker is given training to  improve his speed ");
        }
        if(time > 5)
        {
            Console.WriteLine("The worker should leave the company ");
        }
        Console.ReadKey();
    }
}*/


//write a program using conditional operators to determine whether a year entered through the keyboard is a leap year or not

/*using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter a year:");
        int year = int.Parse(Console.ReadLine());
        string a;
        a = year % 4 == 0 ? "Year is Leap" : "It is not a leap year.";
        Console.WriteLine(a);
        Console.WriteLine("Press any key to continue! ");
        Console.Read();


    }
}*/


//write a program that prints an identity matrix using a for loop, in the other words takes a value n from the user
//and shows the identity table of size n


using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter the size of the identity matrix: ");
        int size = int.Parse(Console.ReadLine());

        for(int i = 0; i < size; i++)
        {
            for(int j = 0; j < size; j++)
            {
                if(i == j)
                {
                    Console.WriteLine(1);
                }
                else
                {
                    Console.WriteLine(0);
                }

            }
        }
    }
}