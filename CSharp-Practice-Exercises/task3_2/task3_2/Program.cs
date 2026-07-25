using System;

class Program
{
    static void Main()
    {
        // Get all the data types defined in the current assembly
        Type[] types = typeof(object).Assembly.GetTypes();

        // Print the names of the data types
        foreach (Type type in types)
        {
            Console.WriteLine(type.FullName);
        }

        // Return 0 to indicate successful execution
        Environment.Exit(0);
    }
}
