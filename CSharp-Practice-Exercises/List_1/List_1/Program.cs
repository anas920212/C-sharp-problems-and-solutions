using System;
using System.Collections.Generic;

class Greek
{
    static void Main()
    {
        //create a new list of integers
        List<int> l = new List<int>();

        //Adding elements to the list
        l.Add(100);
        l.Add(20);
        l.Add(30);
        l.Add(40);
        l.Add(50);
        //l.Remove(40);
        l.Sort();
        //l.Reverse();

        Console.WriteLine("Elements in the list: ");

        foreach(int i in l)
        {
            Console.WriteLine(i);
        }
    }
}

