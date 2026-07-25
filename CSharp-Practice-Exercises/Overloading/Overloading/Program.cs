using System;

class Calculator
{
    public int Add(int a, int b)
    {
        return a + b;
    }

    public double Add(double a, double b)
    {
        return a + b;
    }
}

class Program
{
    static void Main()
    {
        Calculator calculator = new Calculator();

        // Testing the Add methods
        int sumInt = calculator.Add(3, 5);
        double sumDouble = calculator.Add(2.5, 4.7);

        Console.WriteLine($"Sum of integers: {sumInt}");
        Console.WriteLine($"Sum of doubles: {sumDouble}");
    }
}
