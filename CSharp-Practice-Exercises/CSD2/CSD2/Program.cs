using System;
using System.Collections.Generic;

public class PhoneDB
{
    private Dictionary<string, List<string>> telephones;
    private List<string> members;

    public PhoneDB(List<string> names)
    {
        telephones = new Dictionary<string, List<string>>();
        members = names;
    }

    public void AddEntry(string name, string newnumber)
    {
        if (!members.Contains(name))
        {
            throw new ArgumentException("Unknown name");
        }

        if (!telephones.ContainsKey(name))
        {
            telephones.Add(name, new List<string>());
        }

        telephones[name].Add(newnumber);
    }

    public List<string> FindPhones(string name)
    {
        if (!members.Contains(name))
        {
            throw new ArgumentException("Unknown name");
        }

        if (!telephones.ContainsKey(name))
        {
            return new List<string>();
        }

        return telephones[name];
    }

    public void RemoveEntry(string name, string oldnumber)
    {
        if (!members.Contains(name))
        {
            throw new ArgumentException("Unknown name");
        }

        if (!telephones.ContainsKey(name) || !telephones[name].Contains(oldnumber))
        {
            throw new ArgumentException("Phone number not found");
        }

        telephones[name].Remove(oldnumber);
    }
}

class Program
{
    static void Main(string[] args)
    {
        List<string> names = new List<string>() { "Alice", "Bob", "Charlie" };
        PhoneDB phoneDB = new PhoneDB(names);

        phoneDB.AddEntry("Alice", "099-244-8833");
        phoneDB.AddEntry("Alice", "088-332-4441");
        phoneDB.AddEntry("Bob", "333-333-333");

        List<string> alicesNumbers = phoneDB.FindPhones("Alice");
        Console.WriteLine("Alice's phone numbers:");
        foreach (string number in alicesNumbers)
        {
            Console.WriteLine(number);
        }

        phoneDB.RemoveEntry("Alice", "099-244-8833");

        List<string> alicesNumbersAfterRemoval = phoneDB.FindPhones("Alice");
        Console.WriteLine("Alice's phone numbers after removal:");
        foreach (string number in alicesNumbersAfterRemoval)
        {
            Console.WriteLine(number);
        }

        Console.ReadLine();
    }
}
