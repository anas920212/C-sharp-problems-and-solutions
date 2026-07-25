using System;

class People
{
    public void Drink()
    {
        Console.WriteLine("People drink alcohols");


    }
    class Men: People
    {
        public void Eat()
        {
            Console.WriteLine("Men eat meats");
        }
    }
    class Women: People
    {
        public void Chew()
        {
            Console.WriteLine("Women chew gums ");
        }
    }
    class Program
    {
        static void Main()
        {
            Men myMan = new Men();
            Women myWomen = new Women();
            myMan.Eat();
            myWomen.Chew();
        }
    }
}




