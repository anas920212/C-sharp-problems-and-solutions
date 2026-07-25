using System;

namespace Nullable_Tpes
{
    class Program
    {
        static void Main(string[] args)
        {
            /*bool? AreYouMajor = false;

            if(AreYouMajor == true)
            {
                Console.WriteLine("User is Major ");
            }
            else if(AreYouMajor == false)
            {
                Console.WriteLine("User is not major ");
            }
            else
            {
                Console.WriteLine("User did not answer the question ");

            }*/


            int? TicketOnSale = 100;
            int AvailableTickets;

            if(TicketOnSale == null)
            {
                AvailableTickets = 0;

            }
            else
            {
                AvailableTickets = (int)TicketOnSale;
            }
            Console.WriteLine("AvailableTickets = {0}", AvailableTickets );
        }

    }
}
