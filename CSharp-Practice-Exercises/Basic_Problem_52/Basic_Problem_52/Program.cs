

/* System;
namespace Basic_Problem_52;
class Program
{
    struct Person
    {
        public string name;
        public int age;

        public Person(string name, int age)
        {
            this.name = name;
            this.age = age;
        }

        public string ReturnDetails()
        {
            return $"Name: {name}\nAge: {age}";
        }
    }

    static void Main(string[] args)
    {
        Person person = new Person("Aba", 23);

        Console.WriteLine(person.ReturnDetails());

        person.name = "Anas";
        person.age = 34;

        Console.WriteLine(person.ReturnDetails());
    }
}*/

using System;
class Program
{
    static void Main(string[] args)
    {
        decimal grradePointAverage = 3.99872831m;
        int gpInt = (int)grradePointAverage;

        Console.WriteLine(gpInt);
        
    }
}

