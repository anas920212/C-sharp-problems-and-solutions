using System;
using System.Collections.Generic;

namespace List
{
    class Program
    {
        static void Main(string[] args)
        {
            List<string> names = new List<string>();

            //Add elements to the list
            names.Add("Anas");
            names.Add("Mahdi");
            names.Add("Anonno");

            //Access elements by index
            Console.WriteLine(names[0]);

            //modifying an element
            names[1] = "Bhua";

            //removing an element
            names.Remove("Anonno");

            //iterate ober the list 
            foreach (string name in names)
            {
                Console.WriteLine(name);
            }

            if (names.Contains("Anas"))
            {
                Console.WriteLine("Anas is in the list ");
            }
            else
            {
                Console.WriteLine("Anas is not in the list");
            }
        }
    }
}
