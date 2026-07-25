using System;

namespace Arrays
{
    class Program
    {
        static void Main(string[] args)
        {
            //we use array for store multiple data values with same data types 
            
            //int[] EvenNumbers = new int [3]; //[]brackets indicate that we are going to create an array
            string[] Names = new string[3];

           
            Names[0] = "Anas";
            Names[1] = "Mahdi";
            Names[2] = "Anonno";
            
            Console.WriteLine(Names[2]);
            Console.WriteLine(Names[1]);
            Console.WriteLine(Names[0]);
        }
    }

}




//arrays are strongly typed
//arrays can be declared as variable_type [array creating] array name  = new variable_type [how many data are stored in an array]


