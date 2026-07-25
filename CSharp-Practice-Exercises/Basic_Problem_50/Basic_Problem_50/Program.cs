//STRUCTURE

using System;
class Program
{
    struct Person
    {
        public string name;
        public int age;
        public int birthMonth;
        public int number;


        public Person(string name, int age, int birthMonth, int number)
        {
            this.name = name;
            this.age = age;
            this.birthMonth = birthMonth;
            this.number = number;
        }
    }

    static void Main(string[] args)
    {
        Person person = ReturnPerson();

        Console.WriteLine($"{person.name} - {person.age} - {person.birthMonth} - {person.number}");
    }

    static Person ReturnPerson()
    {
        Console.Write("Enter your name: ");
        string name = Console.ReadLine();

        Console.Write("Enter your age: ");
        int age = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter your birthmonth: ");
        int birthmonth = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter your number: ");
        int number = Convert.ToInt32(Console.ReadLine());


        Person person;

        person.name = name;
        person.age = age;
        person.birthMonth = birthmonth;
        person.number = number;

        //return person;

        return new Person(name, age, birthmonth, number);

    }
}
