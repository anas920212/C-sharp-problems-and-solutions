using System;


public class Person
{
    private string name;
    private int age;

    public string GetName()
    {
        return name;
    }

    public void SetName(string newName)
    {
        if (!string.IsNullOrEmpty(newName))
        {
            name = newName;
        }
        else
        {
            Console.WriteLine("Name can not be empty! ");
        }
    }

    public int GetAge()
    {
        return age;

    }

    public void SetAge(int newAge)
    {
        if (newAge >= 0)
        {
            age = newAge;
        }
        else

        {
            Console.WriteLine("Age can not be negative! ");
        }
    }
    public Person(string initialName, int initialAge)
    {
        SetName(initialName);
        SetAge(initialAge);
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"Name:  {name}, Age: {age}");
    }
}

class Program
{
    static void Main ()
    {
        Person person1 = new Person("John Doe", 25);
        Console.WriteLine($"Name: {person1.GetName()}, Age: {person1.GetAge()}");

        person1.SetName("Anas mahdi");
        person1.SetAge(33);

        person1.DisplayInfo();
    }
   
}

