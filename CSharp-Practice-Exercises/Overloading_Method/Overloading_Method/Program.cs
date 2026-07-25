using System;

namespace Overloading_Method
{
    class Program
    {
        static int PlusMethod(int x, int y) //one kind of parameter
        {
            return x + y;
        }
        static double PlusMethod(double x, double y) //another kind of parameter 
        {
            return x + y;
        }
        static long PlusMethod(long x, long y, long z)
        {
            return x + y * z;
        }
        static void Main(string[] args)
        {
            int myNum1 = PlusMethod(8, 10);
            double myNum2 = PlusMethod(6.74, 8.97);
            long myNum3 = PlusMethod(8, 9, 3);
            Console.WriteLine("Int :" + myNum1);
            Console.WriteLine("Double :" + myNum2);
            Console.WriteLine("Float : " + myNum3);
        }
    }
}

    

