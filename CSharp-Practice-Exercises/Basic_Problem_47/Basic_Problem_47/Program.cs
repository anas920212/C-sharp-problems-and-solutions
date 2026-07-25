// Exercise : Area of triangle
/* Ask user for width and height, store them
 * Create functiont to calculate the area 
 * Function should calculate the area using (width * height) /2
 * Call in main and print out the area of the triangle */

/*using System;
class Program
{
    static void Main(string[] args)
    {
        int width = ReadInt("width");

        int height = ReadInt("height");

        Console.WriteLine($"The area is  {CalcArea(width, height)}");

        Console.ReadLine();
    }

    static int CalcArea(int width, int height)
    {
        return (width * height) / 2;
    }

    static int ReadInt(string message)
    {
        Console.WriteLine($"Enter {message}: ");
        return Convert.ToInt32(Console.ReadLine());
    }
}*/


//Show the sum of two numnbers that are taken from users
//as input using Console.WriteLine() method

/*using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("First number: ");
        int num1 = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Second number: ");
        int num2 = Convert.ToInt32(Console.ReadLine());

        int sum = num1 + num2;

        Console.WriteLine("The sum is: " + sum);
        Console.ReadLine(); 
    }
}*/

//Calculate the sum of two numbers where two numbers are taken as
//user inputs and using try TryParse method

/*using System;
class Program
{
    static void Main(string[] args)
    {
        int num1 = ReadInt("First number: ");
        int num2 = ReadInt("Second number: ");

        int sum = num1 + num2;

        Console.WriteLine("The sum is: " + sum);
        Console.ReadLine();
            

    }

    static int ReadInt(string message)
    {
        int value;
        while(true)
        {
            Console.WriteLine($"Enter {message}: ");

            string input = Console.ReadLine();

            if (int.TryParse(input, out value))
            {
                return value;
            }
            else
            {
                Console.WriteLine("Invalid input! Please enter a valid number. ");
            }
        }
    }
}*/

//use the ReadInt() method to make a claculator having the following functions:
//summation,substraction, multiplication, division

using System;
class Program
{
    static void Main(string[] args)
    {
        int num1 = ReadInt("First number: ");
        int num2 = ReadInt("Second number: ");

        int sum = num1 + num2;
        int multiplication = num1 * num2;
        int substraction = num1 - num2;
        int division = num1 / num2;
        int remainder = num1 % num2;

        Console.WriteLine("The sum of first and second number is: " + sum);
        Console.WriteLine("The multiplication of first and second number is " + multiplication);
        Console.WriteLine("The substraction of first and second number is : " + substraction);
        Console.WriteLine("The division of first and second number is : " + division);
        Console.WriteLine("The remainder of first and second number is : " + remainder);
    }

    static int ReadInt(string message)
    {
        Console.WriteLine($"Enter: {message}");
        return Convert.ToInt32(Console.ReadLine());
    }
}