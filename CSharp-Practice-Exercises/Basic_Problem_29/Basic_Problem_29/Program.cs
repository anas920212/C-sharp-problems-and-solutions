//write a program to create a class and instantiate objects from it 

/*class Person
{
    public string Name { get; set; }
    public int Age { get; set; }

    public void Greet()
    {
        Console.WriteLine("Helo, my name is " + Name + "and I'm " + Age + "years old.");
    }
}
namespace Basic_Problem_29
{
    class Program
    {
        static void Main(string[] args)
        {

            //create an object of the person class
            Person person1 = new Person();

            //set the properties of the object
            person1.Name = "John";
            person1.Age = 33;

            person1.Greet();
        }
    }
}*/


//write a program to implement inheritance between two classes

/*using System;

class Person
{
    public string Name { get; set; }
    public int Age { get; set; }

    public void Greet()
    {
        Console.WriteLine("Hello, my name is " + Name + "and I am " + Age + " years old. ");
    }
}

class Student :  Person
{
    public string School { get; set; }

    public void Learn()
    {
        Console.WriteLine("Im a student at " + School + " and I'm learning something new everyday. ");
    }
}

class Program
{
    static void Main(string[] args)
    {
        //setting the properties of the objects 
        Student student1 = new Student();
        student1.Age = 20;
        student1.School = "St Joseph";

        //calling the methods of the objects
        student1.Greet();
        student1.Learn();
    }
}*/

//write a program to implement polymorphism using methid overriding

using System;

class Animal
{
    public virtual void MakeSound()
    {
        Console.WriteLine("The animal makes a sound. ");
    }
}
class Cat : Animal
{
    public override void MakeSound()
    {
        Console.WriteLine("The cat says: Meawo meawo");
    }
}

class Dog : Animal
{
    public override void MakeSound()
    {
        Console.WriteLine("The dog says: Gheu gheu");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Animal animal1 = new Animal();
        Animal animal2 = new Cat();
        Animal animal3 = new Dog();

        animal1.MakeSound();
        animal2.MakeSound();
        animal3.MakeSound();

    }
}