using System;

namespace DataTypes_Conversion
{
    class Program
    {
        static void Main(string[] args)
        {

            //float f = 123.45F;
            //int i = (int)f; //typecast operator

            //int i = Convert.ToInt32(f); //convert class 

            //Console.WriteLine(i );

            //string strNumber = "100";

            string strNumber = "100KK";
            int Result = 0;


            bool IsConversionSuccessful = int.TryParse(strNumber, out Result); //try parse method
            //try parse method returns boolean value as true or false 
            //int i =int.Parse(strNumber); //parse method

            if (IsConversionSuccessful)
            {
                Console.WriteLine(Result);
            }
            else
            {
                Console.WriteLine("Pleasen enter a valid number ");
            }
        }
    }
}
