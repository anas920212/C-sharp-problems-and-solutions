using System;

namespace Abstraction
{

    //Abstract class
    abstract class Animal
    {
        public abstract void animalSound();

        public void Sleep()
        {
            Console.WriteLine("Zzz....");
        }
    }
    class Pig : Animal
    {
        public override void animalSound()
        {
            Console.WriteLine("The pig says wee wee ");
        }

    }
    class Program
    {
        public static void Main(string[] args)
        {
            Pig myPig = new Pig();
            myPig.Sleep();
            myPig.animalSound();
        }
    }
}