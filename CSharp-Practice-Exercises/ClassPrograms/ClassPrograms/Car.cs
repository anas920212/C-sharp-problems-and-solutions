using System;
namespace ClassPrograms
{
    public class Car
    {

        private string carname;
        private string color;

        public string CarName
        {
            get
            {
                return carname;
            }
            set
            {
                carname = value;

            }
        }
        public string Color
        {
            get
            {
                return color;
            }
            set
            {
                color = value;
            }
        }
    }
}