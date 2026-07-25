/*Problem: Complete the "solveMeFirst" to complete the sum of two integers where the value of two integers should be taken as
 input from users */


using System;
using System.Collections.Generic;
using System.IO;
class Solution
{
    static int solveMeFirst(int a, int b)
    {
        return a + b;
    }

    static void Main(string [] args)
    {
        Console.WriteLine("Enter the first number ");
        int val1 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter the second number ");
        int val2 = Convert.ToInt32(Console.ReadLine());
        int sum = solveMeFirst(val1, val2);
        Console.WriteLine("The summation of two numbers is: " + sum);
    
    }
}

