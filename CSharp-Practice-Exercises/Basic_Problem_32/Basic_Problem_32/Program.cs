//write a program to implement abstraction using abstract classes

/*using System;

namespace Basic_Problem_32
{
    abstract class Shape
    {
        public abstract double GetArea();
    }

    class Circle : Shape
    {
        private double radius;

        public Circle(double radius)
        {
            this.radius = radius;
        }

        public override double GetArea()
        {
            return Math.PI * Math.Pow(radius, 2);
        }
    }

    class Rectangle : Shape
    {
        private double length;
        private double width;

        public Rectangle(double length, double width)
        {
            this.length = length;
            this.width = width;
        }

        public override double GetArea()
        {
            return length * width;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Shape circle = new Circle(5);
            Shape rectangle = new Rectangle(4, 6);

            Console.WriteLine("Area of the circle: " + circle.GetArea());
            Console.WriteLine("Area of the rectangle: " + rectangle.GetArea());
        }
    }
}*/


//write a program to implement singleton design pattern

using System;

public sealed class Singleton
{
    private static Singleton instance = null;
    private static readonly object padlock = new object();

    private Singleton()
    {

    }
    public static Singleton Instance
    {
        get
        {
            lock (padlock)
            {
                if(instance == null)
                {
                    instance = new Singleton();
                }
                return instance;
            }
        }
    }

}
public class Program
{
    public static void Main()
    {
        Singleton obj1 = Singleton.Instance;
        Singleton obj2 = Singleton.Instance;
        if(obj1 == obj2)
        {
            Console.WriteLine("Singleton pattern is working!");
        }
        else
        {
            Console.WriteLine("Singleton pattern is not working!");
        }
    }
}
