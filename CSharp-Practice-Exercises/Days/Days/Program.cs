using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter a day of the week (1-7): ");
        int day;
        bool isValidInput = int.TryParse(Console.ReadLine(), out day);

        if (!isValidInput || day < 1 || day > 7)
        {
            Console.WriteLine("Please enter a valid number between 1 and 7");
        }
        else
        {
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
                    Console.WriteLine("Fri");
                    break;
                case 6:
                    Console.WriteLine("Sat");
                    break;
                case 7:
                    Console.WriteLine("Sun");
                    break;
                default:
                    Console.WriteLine("Please enter a valid number between 1 and 7");
                    break;
            }
        }

        Console.ReadLine();
    }
}
