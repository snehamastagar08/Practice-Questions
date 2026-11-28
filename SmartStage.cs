using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_M1
{
    public class Concert
    {
        public int ConcertId { get; set; }
        public string ArtistName { get; set; }
        public string City { get; set; }
        public int SeatsAvailabe { get; set; }
        public int TicketPrice  { get; set; }

        public static List<Concert> ConcertList = new List<Concert>();
    }
    public class SmartStage
    {
        public void AddConcert(int id, string artist, string city, int seats, int price)
        {
            Concert c = new Concert()
            {
                ConcertId = id,
                ArtistName = artist,
                City = city,
                SeatsAvailabe = seats,
                TicketPrice = price
            };
            Concert.ConcertList.Add(c);
        }

        public List<Concert> GetConcertsByCity(string city)
        {
            List<Concert> result = new List<Concert>();

            foreach(var item in Concert.ConcertList)
            {
                if(item.City == city)
                {
                    result.Add(item);
                }
            }
            return result;
        }

        public string CalculateBookingAmount(int id, int tickets, string seatType)
        {
            Concert c = null;
            foreach(var item in Concert.ConcertList)
            {
                if(item.ConcertId == id)
                {
                    c = item;
                    break;
                }
            }
            if(c == null)
            {
                return "Concert not found";
            }

            if(tickets <= 0)
            {
                return "Invalid ticket count";
            }

            if(tickets > c.SeatsAvailabe)
            {
                return "Insufficient seats";
            }

            if(!seatType.Equals("General",StringComparison.OrdinalIgnoreCase) && !seatType.Equals("Premium",StringComparison.OrdinalIgnoreCase) && !seatType.Equals("VIP", StringComparison.OrdinalIgnoreCase))
            {
                return "Invalid seat type";
            }

            double baseprice = tickets * c.TicketPrice;
            double surcharge = 0;
            string msg = "";

            if(seatType.Equals("General", StringComparison.OrdinalIgnoreCase))
            {
                msg = "General Admission";
            }

            else if(seatType.Equals("Premium", StringComparison.OrdinalIgnoreCase))
            {
                msg = "Premium Seating";
                surcharge = 0.3;
            }

            else if(seatType.Equals("VIP", StringComparison.OrdinalIgnoreCase))
            {
                msg = "VIP Experience";
                surcharge = 0.8;
            }

            double final = baseprice + (baseprice * surcharge);

            if(tickets >= 5)
            {
                final = final - (final * 0.1);
            }

            return "Booking: " + msg + ", Artist: " + c.ArtistName + ", Tickets: " + tickets + ", Total Amount: " + final.ToString("F2");
        }
        public static void Main(string[] args)
        {
            SmartStage obj = new SmartStage();

            while(true)
            {
                Console.WriteLine("1.Add Concert");
                Console.WriteLine("2.List by City");
                Console.WriteLine("3.Calculate Booking Amount");
                Console.WriteLine("4.Exit");
                Console.WriteLine("Enter your choice:");
                int choice = int.Parse(Console.ReadLine());

                if(choice == 1)
                {
                    Console.WriteLine("Enter Concert Id:");
                    int Id = int.Parse(Console.ReadLine());

                    Console.WriteLine("Enter Artist Name:");
                    string artist = Console.ReadLine();

                    Console.WriteLine("Enter City:");
                    string city = Console.ReadLine();

                    Console.WriteLine("Enter Seats Available:");
                    int seats = int.Parse(Console.ReadLine());

                    Console.WriteLine("Enter Ticket Price:");
                    int price = int.Parse(Console.ReadLine());

                    obj.AddConcert(Id, artist, city, seats, price);

                    Console.WriteLine("Concert record added successfully");
                }

                else if(choice == 2)
                {
                    Console.WriteLine("Enter City:");
                    string city = Console.ReadLine();

                    List<Concert> ans = obj.GetConcertsByCity(city);

                    Console.WriteLine("Id");
                    Console.WriteLine("Artist");
                    Console.WriteLine("City");
                    Console.WriteLine("Seats");
                    Console.WriteLine("Price");

                    if (ans.Count > 0)
                    {
                        foreach(var item in ans)
                        {
                            Console.WriteLine(item.ConcertId);
                            Console.WriteLine(item.ArtistName);
                            Console.WriteLine(item.City);
                            Console.WriteLine(item.SeatsAvailabe);
                            Console.WriteLine(item.TicketPrice);
                        }
                    }
                    else
                    {
                        Console.WriteLine("No concerts found in city " + city);
                    }

                }

                else if(choice == 3)
                {
                    Console.WriteLine("Enter Concert Id:");
                    int Id = int.Parse(Console.ReadLine());

                    Console.WriteLine("Enter number of tickets:");
                    int ticket = int.Parse(Console.ReadLine());

                    Console.WriteLine("Enter Seat Type");
                    string seatType = Console.ReadLine();

                    Console.WriteLine(obj.CalculateBookingAmount(Id, ticket, seatType));
                }

                else
                {
                    Console.WriteLine("Exiting system. GoodBye!");
                    return;
                }
            }
        }
    }
}
