using System;

public class Rectangle
{
    private int width;
    private int height;

    public int Width
    {
        get
        {
            return width;
        }
        set
        {
            if (value > 0)
            {
                width = value;
            }
            else
            {
                Console.WriteLine("Width must be greater than 0");
            }
        }
    }

    public int Height
    {
        get
        {
            return height;
        }
        set
        {
            if (value > 0)
            {
                height = value;
            }
            else
            {
                Console.WriteLine("Height must be greater than 0");
            }
        }
    }

    public int CalculateArea()
    {
        return Width * Height;
    }
}

class Program
{
    static void Main()
    {
        Rectangle myRectangle = new Rectangle();

        // Using the "set" accessor to assign values
        myRectangle.Width = 5;
        myRectangle.Height = 10;

        // Using the "get" accessor to retrieve values
        Console.WriteLine($"Width: {myRectangle.Width}");
        Console.WriteLine($"Height: {myRectangle.Height}");

        // Calculating and displaying the area
        Console.WriteLine($"Area: {myRectangle.CalculateArea()}");
    }
}
