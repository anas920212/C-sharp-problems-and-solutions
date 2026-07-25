using System;

namespace Ivehicle
{
    public interface IVehicleAction
    {
        void Perform();
    }
    public class Car : IVehicleAction
    {
        public void Perform()
        {
            Lock();
            Go();
        }
        private void Lock()
        {
            Console.WriteLine("Car is Locked ");
        }
        private void Go()
        {
            Console.WriteLine("The car is moving ");
        }
        public class Ship : IVehicleAction
        {
            public void Perform()
            {
                Balance();
                Swim();
            }
            private void Balance()
            {
                Console.WriteLine("The ship is balancing");
            }
            private void Swim()
            {
                Console.WriteLine("The ship is swimming");
            }
        }
        public class Program
        {
            public static void Main(string[] args)
            {
                Car myCar = new Car();
                myCar.Perform();
                Ship myShip = new Ship();
                myShip.Perform();

            }
        }
    }
}
