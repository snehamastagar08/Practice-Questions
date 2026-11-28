using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_M1
{
    public class ParkingReservationException : Exception
    {
        public ParkingReservationException (string message) : base (message)
        {

        }
    }
    public class ParkingReservationValidator
    {
        public string ReserveParkingSlot(int slotNumber, int requestedHours, int availableHours)
        {
            if(slotNumber <= 0)
            {
                throw new ParkingReservationException("Invalid parking slot number");
            }

            if(requestedHours <= 0 ||  availableHours < 0)
            {
                throw new ParkingReservationException("Invalid parking reservation details");
            }

            if(availableHours < requestedHours)
            {
                throw new ParkingReservationException("Invalid parking reservation details");
            }

            int remHours = availableHours - requestedHours;

            return "Parking slot reserved successfully. Remaining Hours: " + remHours;
        }
    }
    public class ParkingException
    {
        public static void Main(string[] args)
        {
            ParkingReservationValidator obj = new ParkingReservationValidator();

            try
            {
                Console.WriteLine("Enter Parking Slot Number");
                int slot = int.Parse(Console.ReadLine());

                Console.WriteLine("Enter Parking Requested Hours");
                int requested = int.Parse(Console.ReadLine());

                Console.WriteLine("Enter Parking Available Hours");
                int available = int.Parse(Console.ReadLine());

                Console.WriteLine(obj.ReserveParkingSlot(slot, requested, available));
            }
            catch(ParkingReservationException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}
