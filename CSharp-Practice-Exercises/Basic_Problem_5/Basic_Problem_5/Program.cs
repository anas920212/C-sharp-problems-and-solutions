//write a program that takes minutes as input and displays the total
//number of hours and minutes

using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter the number of minutes:" );
        int totalMinutes = int.Parse(Console.ReadLine());

        int hours = totalMinutes / 60;
        int minutes = totalMinutes % 60;

        Console.WriteLine($"Total: {hours} hours, and {minutes} Minutes");
    }
    

}

