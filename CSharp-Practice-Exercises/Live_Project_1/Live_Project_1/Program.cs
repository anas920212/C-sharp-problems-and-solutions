using System;
using System.Collections.Generic;

namespace PhoneDbADT
{
    public enum Report
    {
        Ok,
        UnknownName
    }

    //phone
    public class Telephone
    {
        public string Number { get; set;}
        public string Type { get; set; }

        public Telephone(string number, string type)
        {
            Number = number;
            Type = type;
        }

        public override string ToString()
        {
            return $"{ Type}: {Number}";
        }

        //DomTelephone subset of  Phone

        public class DomTelephone : Telephone
        {
            public DomTelephone(string number) : base(number, "Dom")
            { }
        }


        //PhoneDB ADT

        public class PhoneDb
        {
            // telephones: Person <--> Phone
            private Dictionary<string, List<Telephone>> telephones;

            //members are fixed at creation time
            public PhoneDb(IEnumerable<string> members)
            {
                telephones = new Dictionary<string, List<Telephone>>();

                foreach(var member in members)
                {
                    telephones[member] = new List<Telephone>();
                }
            }

            //AddEntry

            public Report AddEntry(string name, Telephone phone)
            {
                if(!telephones.ContainsKey(name))
                {
                    return Report.UnknownName;
                }

                telephones[name].Add(phone);
                return Report.Ok;
            }

            //FindPhones
            public Report FindPhones(string name, out List<Telephone> numbers)
            {
                numbers = new List<Telephone>();

                if(!telephones.ContainsKey(name))
                {
                    return Report.UnknownName;
                }

                numbers = new List<Telephone>(telephones[name]);

                return Report.Ok;
            }

            //RemoveEntry
            public Report RemoveEntry(string name, string number)
            {
                if(!telephones.ContainsKey(name))
                {
                    return Report.UnknownName;
                }

                telephones[name].RemoveAll(p => p.Number == number);
                return Report.Ok;
            }

        }

        class Program
        {
            static void Main(string[] args)
            {
                //Initialize members (no AddPerson in the ADT)
                var members = new List<string> { "John", "Alice" };
                var phoneDb = new PhoneDb(members);

                //Add entries

                phoneDb.AddEntry("John", new Telephone("01760500705", "Mobile"));
                phoneDb.AddEntry("John", new Telephone("01972500705", "Work"));
                phoneDb.AddEntry("John", new DomTelephone("01610500705"));

                //Find Phones

                if(phoneDb.FindPhones("John", out var johnPhones) == Report.Ok)
                {
                    Console.WriteLine("John's phone numbers: ");
                    foreach (var phone in  johnPhones)
                    {
                        Console.WriteLine(phone);
                    }

                }
                else
                {
                    Console.WriteLine("Unknown name: John");
                }

                Console.WriteLine();


                //Remove Entry
                phoneDb.RemoveEntry("John", "01972500705");

                //verify removal
                phoneDb.FindPhones("John", out johnPhones);
                Console.WriteLine("After removal: ");
                foreach(var phone in johnPhones)
                {
                    Console.WriteLine(phone);
                }

                Console.ReadLine();
            }

        }
    }
}