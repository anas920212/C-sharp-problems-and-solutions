//write a program that reads a first nam , last name, and date of birth from user
//and displays everything one after one sequentially 



namespace Basic_Problem_6;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter your first name: ");
        string firstName = Console.ReadLine();

        Console.WriteLine("Enter your last name: ");
        string lastName = Console.ReadLine();

        Console.WriteLine("Enter your date of birth: ");
        string dateofBirth =(Console.ReadLine());


        Console.WriteLine($"Your full name is: {firstName} {lastName}  and your DOB is: {dateofBirth}");
    }
}

