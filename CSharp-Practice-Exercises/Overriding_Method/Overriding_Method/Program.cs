using System;
using Overriding_Method;

namespace Overriding_Method
{
    class Person
    {
        public virtual void Greet()
        {
            Console.WriteLine("Hi I am a person. ");
        }
    }
    class Employee:Person
    {
        public override void Greet()
        {
            Console.WriteLine("Hi I am an employee. ");
        }
    }
    class Student:Person
    {
        public override void Greet()
        {
            Console.WriteLine("Hi I am a student. ");
        }
    }
}
class Program
{
    static void Main (string[] args)
    {
        Person myperson1 = new Person();
        myperson1.Greet();
        Person myPerson2 = new Employee();
        myPerson2.Greet();
        Person myPerson3 = new Student();
        myPerson3.Greet();

       



    }
}
