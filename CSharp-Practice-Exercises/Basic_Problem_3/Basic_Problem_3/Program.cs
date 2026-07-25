//Write a program that converts Centigrade to Fahrenhite

/*using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enete the tempetrature in Centigrade : ");
        double centigrade = double.Parse(Console.ReadLine());

        double fahrenheit = (centigrade * 9 / 5) + 32;

        Console.WriteLine($"Temperature in Fahrenheit : {fahrenheit}");
    }
} */


//Write a program that converts Fahrenheit to Centigrade

using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter the temperature in Fahrenheit: ");
        double farenheit = double.Parse(Console.ReadLine());

        double centigrade = ((farenheit - 32) /1.8);

        Console.WriteLine($"The temperature in Centigrade is :{centigrade}");

    }
}
