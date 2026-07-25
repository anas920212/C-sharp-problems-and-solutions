using System;

namespace ControlFlowBasicConcept
{
    class Program
    {
        static void Main(string[] args)
        {
            var input = Console.ReadLine();
            if (input == "Hello")
            {
                Console.WriteLine("Hey how are you?");
            }
            else if (input == "Hey any questions?")
            {
                Console.WriteLine("Sorry I just can greet you, nothing else");
            }
            else
            {
                Console.WriteLine("I can only answer your question, nothing else");
            }
            //var input = Console.ReadLine();
            switch (input)
            {
                case "Hello":
                    Console.WriteLine("Hi how are you?");
                    break;
                case "Im well, thank you":

                    Console.WriteLine("Good to hear my dear, im well also");
                    break;
                default:
                    Console.WriteLine("Yeah, this is too hard for me!");
                    break;

            }
        }
    }
}
