//write a program to read and print the elements of an array

/*using System;
namespace Basic_Problem_19;
class Program
{
    static void Main(string[] args)
    {
        int[] arr = new int[5]; //initializing an array of size 5
        Console.WriteLine("Enter 5 elements: ");


        //read input from user and store in array
        for(int i = 0; i <5; i++)
        {
            arr[i] = int.Parse(Console.ReadLine());
    
        }
        Console.WriteLine("Elements in array: ");

        //print the array elements
        for(int i= 0; i<5; i++)
        {
            Console.WriteLine(arr[i] + "");
        }
    }
}*/


// create an array

/*using System;

class Program
{
    static void Main(string[] args)
    {
        string[] cars = new string[4]{ "anas", "mahdi", "anonno", "mohammad"};

        Console.WriteLine(cars[1]);
    }
}*/


//creating for loop in arrays

/*using System;

class Program
{
    static void Main(string[] args)
    {
        string[] cars = { "Toyota", "BMW", "Mazda", "Marcedez Benz" };
        for(int i= 0; i<cars.Length; i++)
        {
            Console.WriteLine(cars[i]);
        }
    }
}*/

// write a program to read and print elements of an array

/*using System;
class Program
{
    static void Main(string[] args)
    {
        int[] arr = new int[5]; //initiliazing the array of size 5
        Console.WriteLine("Enter 5 elements: ");

        //read input from user and store in array
        for(int i= 0; i<5; i++)
        {
            arr[i] = int.Parse(Console.ReadLine());
        }

        Console.WriteLine("Elements in array: ");
        //print array elements
        for(int i=0; i<5; i++)
        {
            Console.WriteLine(arr[i] + "");
        }
    }
}*/

//write a ptrogra to insert an elemement in an array

using System;
class Program
{
    static void Main(string[] args)
    {
        int[] arr = new int[5]; //initializing an array of size 5
        Console.WriteLine("Enter 5 elements: ");

        //read input from user and store in an array
        for(int i = 0; i < 5; i++)
        {
            arr[i] = int.Parse(Console.ReadLine());
        }
        Console.WriteLine("Enter the element to insert: ");
        int num = int.Parse(Console.ReadLine());

        //creating a new array with size increased by 1
        int[] newArr = new int[6];

        //copy all elements of original array to new array
        for(int i = 0; i < 5; i++)
        {
            newArr[i] = arr[i];

        }

        //insert the new element inthe last index of new array
        newArr[5] = num;

        Console.WriteLine("Elements in array: ");

        //print array elements
        for(int i = 0; i < 6; i++)
        {
            Console.WriteLine(newArr[i] + " ");
        }
    }
}


