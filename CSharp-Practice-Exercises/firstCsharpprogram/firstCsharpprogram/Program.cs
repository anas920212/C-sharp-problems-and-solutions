using System;

namespace MyApplication
{
    class Car
    {
        public string model;
        public string color;
        public int year;

        //creating a class constructor with multiple parameters
        public Car(string modelName, string modelColor, int modelYear)
        {
            model = modelName;
            color = modelColor;
            year = modelYear;
        }
        static void Main(string[] args)
        {
            Car Ford = new Car("Mustang", "Red", 1992);
            Console.WriteLine(Ford.color + " " + Ford.model + " " + Ford.year);
        }
    }
}
