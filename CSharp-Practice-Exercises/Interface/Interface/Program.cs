using System;

// Define an interface
public interface IShape
{
    void Draw();
    double CalculateArea();
}

// Implement the interface in a class
public class Circle : IShape
{
    public void Draw()
    {
        Console.WriteLine("Drawing a circle");
    }

    public double CalculateArea()
    {
        // Calculation logic for circle's area
        return Math.PI * Math.Pow(radius, 2);
    }

    // Additional properties for a circle
    private double radius = 0;

    public double Radius
    {
        get { return radius; }
        set { radius = value; }
    }
}

class Program
{
    static void Main()
    {
        // Create an instance of the Circle class
        Circle myCircle = new Circle();
        myCircle.Radius = 5;

        // Use methods from the interface
        myCircle.Draw();
        Console.WriteLine($"Area: {myCircle.CalculateArea()}");
    }
}
