using System;

class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("This is my first calculator  \n ");

        Console.WriteLine("Please enter the first number  \n");
        string FirstNumber = Convert.ToString(Console.ReadLine());

        if (string.IsNullOrEmpty(FirstNumber))
        {
            Console.WriteLine("You must enter a number! ");
            return;
        }
        int FirstInput = Convert.ToInt32(FirstNumber);

        Console.WriteLine("Please enter the operator from '+' '-' '*' '/'  \n");
        char Operator = Convert.ToChar(Console.ReadLine());

        Console.WriteLine("Please enter the second number  \n");
        string SecondNumber = Convert.ToString(Console.ReadLine());

        switch (Operator)
        {
            case '+':
                Console.WriteLine("The result is " + (FirstNumber + SecondNumber) + "\n");
                break;

            case '-':
                Console.WriteLine("The result is " + (FirstNumber - SecondNumber) + "\n");
                break;

            case '*':
                Console.WriteLine("The result is " + FirstNumber * SecondNumber + "\n");
                break;

            case '/':
                Console.WriteLine("The result is " + FirstNumber / SecondNumber + "\n");
                break;

        }
    }
}