using System;

namespace Interface_2
{
    //interface
    interface IAnimal
    {
        void animalSound(); //interface method(does not have a body)
        void animalFood();
    }
    class Pig: IAnimal  //pig implements the IAnimal interface 
    {
        public void animalSound() //the body of animalSound() is provided here 
        {
            Console.WriteLine("The pig says: wee wee");
        }
        public void animalFood()
        {
            Console.WriteLine("The pig eats garbage ");
        }
    }
    class Dog: IAnimal
    {
        public void animalSound()
        {
            Console.WriteLine("The dog says: bow wow");
        }
        public void animalFood()
        {
            Console.WriteLine("The dog eats meat");
        }
    }
    class Cat : IAnimal
    {
        public void animalSound()
        {
            Console.WriteLine("The cat says: meawo meawo");
        }
        public void animalFood()
        {
            Console.WriteLine("The cat eats fish ");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Pig myPig = new Pig(); //creating a pig object 
            myPig.animalSound();
            myPig.animalFood();
            Dog myDog = new Dog(); //creating a dog object 
            myDog.animalSound();
            myDog.animalFood();
            Cat myCat = new Cat(); //creating a cat object
            myCat.animalSound();
            myCat.animalFood();
        }
    }
}
