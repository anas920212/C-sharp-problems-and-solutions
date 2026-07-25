using System;

public class Robot
{
    // Constructor
    public Robot()
    {
        Console.WriteLine("Robot is waking up. Getting ready...");
        // More initialization code goes here
    }
}

class Program
{
    static void Main()
    {
        // Creating a new Robot instance
        Robot myRobot = new Robot();
        // The constructor is automatically called during the creation of the object
    }
}