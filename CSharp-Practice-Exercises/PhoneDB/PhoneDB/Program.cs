using System;
using System.Collections.Generic;
using System.Linq;



[STAThread]
static void Main(string[] args)
{
}


public class Person
{
    public string Name { get; set; }
    public string Address { get; set; }
}

public class Phone
{
    public string Number { get; set; }
    public string Type { get; set; }
}

public class PhoneDBO
{
    private Dictionary<Person, Phone> telephones;
    private HashSet<Person> members;

    public PhoneDBO()
    {
        telephones = new Dictionary<Person, Phone>();
        members = new HashSet<Person>();
    }

    public void AddEntry(Person person, Phone phone)
    {
        if (!members.Contains(person))
        {
            members.Add(person);
        }
        telephones[person] = phone;
    }

    public Phone FindPhone(Person person)
    {
        if (telephones.ContainsKey(person))
        {
            return telephones[person];
        }
        else
        {
            return null;
        }
    }

    public void RemoveEntry(Person person)
    {
        if (telephones.ContainsKey(person))
        {
            telephones.Remove(person);
        }
        members.Remove(person);
    }
}

