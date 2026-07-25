using System;

public class MyClass
{
    private void MyPrivateMethod()
    {
        Console.WriteLine("Executing private method");
    }

    public void PublicMethod()
    {
        Console.WriteLine("Executing public method");

        // Can call MyPrivateMethod within the same class
        MyPrivateMethod();
    }
}

class Program
{
    static void Main()
    {
        MyClass myObject = new MyClass();

        // Calling the public method, which in turn calls the private method
        myObject.PublicMethod();
    }
}
