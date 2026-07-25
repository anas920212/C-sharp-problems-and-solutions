using System;

namespace Assignment_01
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Please insert the minute in number ");

            string minuteInput = Console.ReadLine();

            int minute = int.Parse(minuteInput);

            Console.WriteLine("The followed input number of minute is " + (minute*60) + " Seconds");
        }
    }
}
