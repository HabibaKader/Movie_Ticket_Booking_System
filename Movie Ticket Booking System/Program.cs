using Movie_Ticket_Booking_System.Enum;

namespace Movie_Ticket_Booking_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cinema cinema = new Cinema();

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"\nEnter data for Ticket {i + 1}:");

                Console.Write("Movie Name: ");
                string movieName = Console.ReadLine();

                Console.Write("Ticket Type (0=Standard, 1=VIP, 2=IMAX): ");
                TicketType type = (TicketType)int.Parse(Console.ReadLine());

                Console.Write("Seat Row (A-Z): ");
                char row = char.Parse(Console.ReadLine());

                Console.Write("Seat Number: ");
                int number = int.Parse(Console.ReadLine());

                Console.Write("Price: ");
                double price = double.Parse(Console.ReadLine());

                Ticket ticket = new Ticket(movieName, type, new SeatLocation(row, number), price);
                cinema.AddTicket(ticket);
            }

            Console.WriteLine("\n===== All Tickets =====");

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine(cinema[i]);
            }

            Console.WriteLine("\nSearch by Movie");
            Console.Write("Enter movie name: ");
            string searchName = Console.ReadLine();

            var found = cinema.GetMovie(searchName);

            if (found != null)
                Console.WriteLine("Found: " + found);
            else
                Console.WriteLine("Movie not found.");

            Console.WriteLine($"\nTotal Tickets Sold: {Ticket.GetTotalTicketsSold()}");

            Console.WriteLine("\nBooking References:");
            Console.WriteLine(BookingHelper.GenerateBookingReference());
            Console.WriteLine(BookingHelper.GenerateBookingReference());

            Console.WriteLine("\nGroup Discount (5 tickets, 80 EGP each):");
            double discounted = BookingHelper.CalcGroupDiscount(5, 80);
            Console.WriteLine($"Total after discount: {discounted} EGP");
        }
    }
}
