using System;

public abstract class Customer
{
    public abstract void Print();

}
namespace Abstract_Class
{
    public class Program : Customer
    {
        public override void Print()
        {
            Console.WriteLine("Print Method");
        }
        public static void Main(string [] args)
        {
            Customer C = new Program();
            C.Print();

        }
    }
}

