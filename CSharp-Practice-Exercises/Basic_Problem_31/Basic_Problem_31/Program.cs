//write a program to demonstrate encapsulation using private access modifiers

/*using System;
class Person
{
    private string name;
    private int age;

    public void SetName(string n)
    {
        name = n;
    }

    public string GetName()
    {
        return name;
    }

    public void SetAge(int a)
    {
        if (a < 0)
        {
            Console.WriteLine("Age can not be negative ");
            age = 0;
        }
        else
        {
            age = a;

        }


    }
    public int GetAge()
    {
        return age;
    }
}
class Progam
{
    static void Main(string[] args)
    {
        Person p = new Person();
        p.SetName("John");
        p.SetAge(30);

        Console.WriteLine("Name: " + p.GetName());
        Console.WriteLine("Age: "  + p.GetAge());

    }
}*/


//write a progra to demonstrate encapsulation using properties

/*using System;
class Person
{
    private string name;
    private int age;

    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    public int Age
    {
        get { return age; }
        set
        {
            if (value < 0 )
            {
                Console.WriteLine("Age can not be negative! ");
                age = 0;
            }
            else
            {
                age = value;
            }
        }
    }
}
class Program
{
    static void Main(string[] args)
    {
        Person p = new Person();
        p.Name = "John";
        p.Age = 39;

        Console.WriteLine("Name: " + p.Name);
        Console.WriteLine("Age " + p.Age);
    }
}*/

//write a program to demonstrate encapsulation using interfaces

using System;

interface IAnimal
{
    public void MakeSound()
    {
        Console.WriteLine("Animal makes sound! ");
    }

}
class Dog : IAnimal
{
    public void MakeSound()
    {
        Console.WriteLine("The dog says gheu gheu! ");
    }
}
class Cat :  IAnimal
{
    public void MakeSound()
    {
        Console.WriteLine("The cat says meaow meaow! ");
    }

}
class Program
{
    static void Main(string[] args)
    {
        IAnimal dog = new Dog();
        IAnimal cat = new Cat();

        dog.MakeSound();
        cat.MakeSound();
    }
}