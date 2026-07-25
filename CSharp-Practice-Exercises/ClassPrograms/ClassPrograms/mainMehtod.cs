using System;
namespace ClassPrograms
{
    public class mainMehtod
    {
            static void Main(string []args)
            {
                Car c = new Car();
                c.CarName = "Fortuner";
                c.Color = "White";
                Console.WriteLine("Car Name : " + c.CarName);
                Console.WriteLine("Car Color: " + c.Color);
                Console.ReadLine();
            }
        }

    }

