using System;

interface IAnimal
{
    void Hunt();
    void Sleep();
}


class Tiger : IAnimal
{
    public void Hunt()
    {
        Console.WriteLine("Tiger hunt Anas");
    }
    public void Sleep()
    {
        Console.WriteLine("Tiger sleep 5 days");
    }
}


class Lion : IAnimal
{
    public void Hunt()
    {
        Console.WriteLine("Lion hunt Sunom");
    }
    public void Sleep()
    {
        Console.WriteLine("Lion sleep 20 days");


    }
}


public class Program
{
    public static void Main(string[] args)
    {
        Lion lion = new Lion();
        lion.Hunt();
        lion.Sleep();

        Tiger tiger = new Tiger();
        tiger.Hunt();
        tiger.Sleep();

    }
}