using System;

namespace Polymorphism
{
    class Animal  //parent class
    {
        public virtual void animalSound()
        {
            Console.WriteLine("The animal makes a sound");
        }
    }
    class Pig : Animal //child class/derived class 
    {
        public override void animalSound()
        {
            Console.WriteLine("The pig says wee wee");
        }
    }
    class Dog : Animal
    {
        public override void animalSound()
        {
          
            {
                Console.WriteLine("The dog says bow wow");
            }
        }
    }
    class program
    {

        static void Main(string[] args)
        {
            Animal myAnimal = new Animal();
            Animal myPig = new Pig();
            Animal myDog = new Dog();
            myAnimal.animalSound();
            myPig.animalSound();
            myDog.animalSound();


        }
    }
}