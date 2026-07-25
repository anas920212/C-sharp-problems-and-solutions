using System;
using System.Collections.Generic;
using System.Linq;

public class PPerson
{
    public string Name { get; set; }
}

public class PPhone
{
    public string Number { get; set; }
}

public class PhoneDB
{
    private List<PPerson> members;
    private Dictionary<PPerson, List<PPhone>> telephones;

    public PhoneDB(IEnumerable<string> names)
    {
        members = names.Select(name => new PPerson { Name = name }).ToList();
        telephones = new Dictionary<PPerson, List<PPhone>>();
    }

    public void AddEntry(PPerson name, PPhone newNumber)
    {
        if (!members.Contains(name))
        {
            throw new ArgumentException("Unknown name");
        }

        if (!telephones.ContainsKey(name))
        {
            telephones[name] = new List<PPhone>();
        }

        if (telephones[name].Contains(newNumber))
        {
            throw new ArgumentException("Phone number already exists for this person");
        }

        telephones[name].Add(newNumber);
    }

    public List<PPhone> FindPhones(PPerson name)
    {
        if (!telephones.ContainsKey(name))
        {
            throw new ArgumentException("Unknown name");
        }

        return telephones[name];
    }

    public void RemoveEntry(PPerson name, PPhone oldNumber)
    {
        if (!members.Contains(name))
        {
            throw new ArgumentException("Unknown name");
        }

        if (!telephones.ContainsKey(name))
        {
            throw new ArgumentException("No phone numbers found for this person");
        }

        if (!telephones[name].Contains(oldNumber))
        {
            throw new ArgumentException("Phone number not found for this person");
        }

        telephones[name].Remove(oldNumber);

        if (telephones[name].Count == 0)
        {
            telephones.Remove(name);
        }
    }

    public void RemovePerson(PPerson name)
    {
        if (!members.Contains(name))
        {
            throw new ArgumentException("Unknown name");
        }

        members.Remove(name);

        if (telephones.ContainsKey(name))
        {
            telephones.Remove(name);
        }
    }

    public void UpdateName(PPerson oldName, PPerson newName)
    {
        if (!members.Contains(oldName))
        {
            throw new ArgumentException("Unknown name");
        }

        if (members.Contains(newName))
        {
            throw new ArgumentException("Name already exists in phone book");
        }

        members[members.IndexOf(oldName)] = newName;

        if (telephones.ContainsKey(oldName))
        {
            telephones[newName] = telephones[oldName];
            telephones.Remove(oldName);
        }
    }

    public void UpdatePhone(PPerson name, PPhone oldNumber, PPhone newNumber)
    {
        if (!members.Contains(name))
        {
            throw new ArgumentException("Unknown name");
        }

        if (!telephones.ContainsKey(name))
        {
            throw new ArgumentException("No phone numbers found for this person");
        }

        if (!telephones[name].Contains(oldNumber))
        {
            throw new ArgumentException("Phone number not found for this person");
        }

        if (telephones[name].Contains(newNumber))
        {
            throw new ArgumentException("Phone number already exists for this person");
        }

        telephones[name][telephones[name].IndexOf(oldNumber)] = newNumber;
    }

    public static void Main()
    {
        // Code to test PhoneDB class
    }
}
