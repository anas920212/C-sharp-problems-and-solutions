//write a program to calculate the sum of 5 numbers using an array 

/*using System;
class Program
{
    static void Main(string[] args)
    {
        int[] arr = new int[5]; //initializing the array of size 5
        int sum = 0;

        Console.WriteLine("Enter 5 numbers: ");

        //read the input from user and store in an array
        for(int i = 0; i < 5; i++)
        {
            arr[i] = int.Parse(Console.ReadLine());
        }

        //Calculate the sum of array elements
        for(int i = 0; i < 5;  i++)
        {
            sum += arr[i];
        }
        Console.WriteLine($"The sum of the numbers: " + sum);
    }
}*/

//write a program to sort all the elements of an array and find the largest element from that array

/*using System;
class Program
{
    static void Main(string[] args)
    {
        int[] arr = { 4, 2, 7, 1, 9, 3, 6, 5, 8 };
        int n = arr.Length;

        Array.Sort(arr);

        Console.WriteLine("Sorted array: ");
        foreach(int i in arr)
        {
            Console.WriteLine(i);
        }
        Console.WriteLine();

        Console.WriteLine($"The largest element in the array is: " + arr[n-1]);
    }
}*/

//write a program to find the largest element in an array

/*using System;

class Program
{
    static void Main()
    {
        int[] arr = {4,2,7,1,9,3,6,5,8};
        int n = arr.Length;

        int max = arr[0];
        for(int i=1; i<n; i++)
        {
            if (arr[i] > max)
            {
                max = arr[i];
            }
            
        }
        Console.WriteLine($"The largest element in the array is: " + max);
    }
}*/


//write a program to delete an element from an array at a specified position

/*using System;
class Program
{
    static void Main(string[] args)
    {
        int[] arr = {1,2,3,4,5};
        int pos = 3; //position of the element to be deleted

        Console.WriteLine("Original array: " + string.Join(",",arr)); 

        //delete the element at specified position
        for(int i = pos - 1; i < arr.Length-1; i++)
        {
            arr[i] = arr[i + 1];
        }
        Array.Resize(ref arr, arr.Length - 1);

        Console.WriteLine("Updated array: " + string.Join(", ", arr));

    }
}*/

//write a program to fimd the reverse of an array

using System;
class Program
{
    static void Main(string[] args)
    {
        int[] arr = { 1, 2, 3, 4, 5 };
        int[] reversedArray = new int[arr.Length];

        for(int i = 0; i <arr.Length; i++)
        {
            reversedArray[i] = arr[arr.Length - i - 1];

        }
        Console.WriteLine("Original Array: ");
        foreach(int num in arr)
        {
            Console.WriteLine(num + " ");
        }
        Console.WriteLine("\n Reversed Array: ");
        foreach(int num in reversedArray)
        {
            Console.WriteLine(num + "");
        }
            
    }
}

