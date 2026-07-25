//write a program that converts specified days into years,weeks and the rest of the days 

namespace Basic_Problem_7;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter the number of the days: ");
        int days = int.Parse(Console.ReadLine());

        int years = days / 365;
        int remaining_days = days % 365;
        int weeks = remaining_days / 7;
        int remanining_days_2 = remaining_days % 7;

        Console.WriteLine($"{days} days = {years} years, {weeks} weeks and {remanining_days_2} days ");

    }
}

