using System;

class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("This is my first calculator \n");

        Console.Write("Enter your first number: ");
        if (!int.TryParse(Console.ReadLine(), out int FirstNumber))
        {
            Console.WriteLine("Invalid number! ");
            return;
        }
        Console.Write("Enter an operator (+, -, *, /): ");
        string opInput = Console.ReadLine();
        if (string.IsNullOrEmpty(opInput))
        {
            Console.WriteLine("Operator can not be empty! ");
            return;
        }
        char Operator = opInput[0];

        Console.Write("Enter the second number: ");
        if (!int.TryParse(Console.ReadLine(), out int SecondNumber))
            {
            Console.WriteLine("Invalid Number! ");
            return;

        }

        switch(Operator)
        {
            case '+':
                Console.WriteLine("The result is {FirstNumber + SecondNumber} \n");
                break;
            case '-':
                Console.WriteLine("The result is {FirstNumber - SecondNumber} \n");
                break;
            case '*':
                Console.WriteLine("The result is {FirstNumber * SecondNumber} \n");
                break;
            case '/':
                if (SecondNumber == 0)
                    Console.WriteLine("Can not divide by zero! ");
                else
                    Console.WriteLine($"The result is {FirstNumber/SecondNumber} \n");
                break;
            default:
                Console.WriteLine("Invalid operator! ");
                break;
        }

    }
}



