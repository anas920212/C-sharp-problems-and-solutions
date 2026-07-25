using System;

class Shape
{
    public virtual void Draw()
    {
        Console.WriteLine("Drawing a shape");
    }
}

class Circle : Shape
{
    public override void Draw()
    {
        Console.WriteLine("Drawing a circle");
    }
}

// Usage
class Program
{
    static void Main()
    {
        Shape myShape = new Circle();
        myShape.Draw();  // Calls Circle's Draw method
    }
}

