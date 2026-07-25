using System;

public abstract class Shape
{
    public abstract void Draw();
}

public class Circle : Shape
{
    public override void Draw()
    {
        Console.WriteLine("Drawing a circle");
    }
}

class Program
{
    static void Main()
    {
        Shape myShape = new Circle();
        myShape.Draw();  // Calls Circle's Draw method
    }
}
