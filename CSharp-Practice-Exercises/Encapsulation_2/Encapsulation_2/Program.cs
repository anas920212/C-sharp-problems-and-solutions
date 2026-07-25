using System;

namespace Encapsulation_2
{
    class Program
    {
        public class Employee
        {
            //Make field private
            private int empExperience;
            public int AnasExperience
            {
                get
                {
                    return empExperience;
                }
                set
                {
                    empExperience = value;
                }
            }
     
        }
        static void Main(string[]args)
        {
            Employee objEmployee = new Employee(); //new object "Employee" creation
            objEmployee.AnasExperience = 5;

            Console.WriteLine("Employee Experience has value of  " + objEmployee.AnasExperience + " years");
            Console.WriteLine(" \n Press any key to exit! ");
            Console.ReadLine();
        }
    }
}
