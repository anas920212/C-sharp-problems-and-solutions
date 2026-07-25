using System;

namespace Interface_Icar
{
    interface ICar
    {
        void DriveCar();
    }
    // Real Object
    public class Car : ICar
    {
        public void DriveCar()
        {
            Console.WriteLine("Car has been driven!");
        }
    }
    // Proxy Object
    public class ProxyCar : ICar
    {
        private Driver driver;
        private ICar realCar;
        public ProxyCar(Driver driver)
        {
            this.driver = driver;
            this.realCar = new Car();
        }
        public void DriveCar()
        {
            if (driver.Age < 18)
                Console.WriteLine("Sorry, the driver is too young to drive.");

            else
                this.realCar.DriveCar();
        }
    }
    public class Driver
    {
        public int Age { get; set; }
        public Driver(int age)
        {
            this.Age = age;
        }
    }

    public class Program
    {
        public static void Main(string[] args)
        {
          

           
            //Driver oldDriver = new Driver(98);
            Console.WriteLine("Enter the driver's age: ");
            int driverAge = int.Parse(Console.ReadLine());
            Console.WriteLine("The age of driver is " + driverAge);
            Driver driver = new Driver(driverAge);


            ProxyCar Driver = new ProxyCar(driver);
            //ProxyCar carForOldDriver = new ProxyCar(oldDriver);


            Console.WriteLine();
            Driver.DriveCar();
            //Console.WriteLine();
            //carForOldDriver.DriveCar();



        }
    }
}
