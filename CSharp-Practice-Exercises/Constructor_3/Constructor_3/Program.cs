using System;

class Person
{
    public string name { get; set; }
    public int age { get; set; }
    public string sex { get; set; }

    public Person(string Name,int Age, string Sex)
    {
        this.name = Name;
        this.age = Age;
        this.sex = Sex;
        Console.WriteLine("His name is " + Name + " , he is " + Age +" years old and " + "he is " + Sex);
    }
}
class Program
{
    static void Main(string[] args)
    {
        Person P = new Person("Anas", 30, "male");

    }
}