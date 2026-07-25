//using System;

namespace Enum
{
    class Program
    {
        enum Months
        {
            January, //0
            February, //1
            March, //2
            April, //3
            
        }

    static void Main()
        {
            int myMonth = (int)Months.February;
            Console.WriteLine(myMonth);
        }

    }
}
