/*using System;
namespace Basic_Problem_35;
class Program
{
    static void Main(string[] args)
    {
        int x = 5;
        int y = 7;
        Console.WriteLine(x%y);
    }
}*/

//write a program that copies the values of one array to a second array in
//a reverse order

/*using System;
class Program
{
    static void Main(string[] args)
    {
        int[] array1 = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        int[] array2 = new int[10];
        Console.WriteLine("Array1 Values: ");
        for(int i = 0; i <10; i++)
        {
            Console.WriteLine(array1[i]);
        }
        int j = 9;
        Console.WriteLine("Copied values to the Array2 in Reverse order ");
        for (int i = 0; i < 10; i++)
        {
            array2[i] = array1[j];
            j--;
        }
        for(int i = 0; i <10; i++)
        {
            Console.WriteLine(array2[i]);
            //Console.WriteLine("");
        }
    }
}*/

// if the lengths of the sides of a triangle are denoted by a,b,c, then the area of the
//triangle is given by : Area = S*S(S-a)(S-b)(S-c) where S = (a+b+c)/2

using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter side A: ");
        double a = double.Parse(Console.ReadLine());
        Console.WriteLine("Enter side B: ");
        double b = double.Parse(Console.ReadLine());
        Console.WriteLine("Enter side C: ");
        double c = double.Parse(Console.ReadLine());
        double S = (a + b + c) / 2;
        double Area = S * Math.Sqrt(S*(S-a)*(S-b)*(S-c));
        Console.WriteLine("Area of the triangle is: " + Area);
        Console.ReadKey();
    }
}
