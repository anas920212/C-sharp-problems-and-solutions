//write a program to create a text file and write some data to it.

/*using System;
using System.IO;


class Program
{
    static void Main(string[] args)
    {
        try
        {
            //open text file for writing
            StreamWriter writer = new StreamWriter("data.txt");

            //write some data to the file
            writer.WriteLine("Helo World!");
            writer.WriteLine("This is some text in a file.");

            //close the writer to save the file
            writer.Close();

        }
        catch(Exception e)
        {
            Console.WriteLine("Error: " + e.Message);
        }
    }
}*/

//write a program to read data from a text file and display it on the screen

/*using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            //open the text file for reading
            StreamReader reader = new StreamReader("data.txt");

            //read and display the file contents
            string line;
            while((line = reader.ReadLine()) != null)
            {
                Console.WriteLine("Line");
            }

            //close the reader when done
            reader.Close();

        }
        catch(Exception e)
        {
            Console.WriteLine("Error: " + e.Message);
        }
    }
}*/

//write a program to create a binary file and write some data to it.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            //create a binary file for writing
            FileStream stream = new FileStream("data.bin", FileMode.Create);
            BinaryWriter writer = new BinaryWriter(stream);

            //write some data to the file
            writer.Write("Hello");
            writer.Write(123);

            //close the writer to save the file
            writer.Close();

        }
        catch(Exception e)
        {
            Console.WriteLine("Error: " + e.Message);
        }
    }
}