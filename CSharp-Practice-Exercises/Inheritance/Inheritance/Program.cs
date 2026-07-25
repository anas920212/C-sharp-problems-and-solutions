using System;
public class Program
{
    class Person //base class(parent class) 
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public string FullName()
        {
            return FirstName + " " + LastName;
        }
    }
    class Employee:Person
    {
        public int EmployeeId { get; set; }
        public string CompanyName { get; set; }

       
    }

    public static void Main(string[] args)
    {
        Employee emp = new Employee();
        emp.FirstName = "Anas";
        emp.LastName = "Mahdi";
        emp.EmployeeId = 98;
        emp.CompanyName = "Google";


        Console.WriteLine(emp.FullName());
        Console.WriteLine(emp.EmployeeId);
        Console.WriteLine(emp.CompanyName);

    }
}