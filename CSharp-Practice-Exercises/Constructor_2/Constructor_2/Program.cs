using System;

namespace Constructor_2
{
   class Car
    {
        //properties
        public string Model { get; set; }
        public int Year { get; set; }
        //Constructor
        public Car(string model, int year)
        {
            Model = model;
            Year = year;
            Console.WriteLine("A new car model is created with model " + model + " year: " + year);
        }
    }
    class Bike
    {
        public string Model { get; set; }
        public int Year { get; set; }

        public Bike (string model, int year)
        {
            Model = model;
            Year = year;
            Console.WriteLine("A bike model is created with model " + model + " " +  year);
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            //creating a new car object using the constructor
            Car myCar = new Car("Toyota", 2024);
            Bike myBike = new Bike("Suzuki", 2023);

            
        }
    }
}
