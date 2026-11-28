using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Practice_M1
{
    public class ParkingManagementValidator
    {
        public string EvaluateParkingAvailabiltity(int[,] parkingSlots, int floorCount, int slotsPerFloor)
        {
            if(parkingSlots.Length == 0)
            {
                return "Invalid Input";
            }

            if (parkingSlots.GetLength(0) != floorCount || parkingSlots.GetLength(1) != slotsPerFloor)
            {
                return "Invalid input";
            }

            int totalavailable = 0;
            int totaloccupied = 0;
            string result = "";

            for (int i = 0;i<floorCount; i++)
            {
                int available = 0;
                int occupied = 0;

                for(int j = 0;j<slotsPerFloor;j++)
                {
                    if (parkingSlots[i,j] != 0 && parkingSlots[i,j] != 1)
                    {
                        return "Invalid Input";
                    }

                    if (parkingSlots[i,j] == 0)
                    {
                        available++;
                    }
                    else
                    {
                        occupied++;
                    }
                }

                totalavailable += available;
                totaloccupied += occupied;

                result += "Floor " + (i + 1) + ":\n";
                result += "Available Slots: " + available + "\n";
                result += "Occupied Slots: " + occupied + "\n";
            }

            string status = "";

            if(totalavailable > 0)
            {
                status += "Parking Available";
            }
            else
            {
                status += "Parking Full";
            }
            result += "Overall Available Slots: " + totalavailable + "\n";
            result += "Overall Occupied Slots: " + totaloccupied + "\n";
            result += "Parking Status: " + status;

            return result;
        }
    }
    public class SmartParkingArray
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Enter Number of Floors:");
            int floorCount = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter number of Parking Slots per Floor");
            int slotsPerFloor = int.Parse(Console.ReadLine());

            if(floorCount <= 0 || slotsPerFloor <= 0)
            {
                Console.WriteLine("Invalid input");
            }

            int[,] arr = new int[floorCount, slotsPerFloor];

            for(int i = 0; i< floorCount; i++)
            {
                Console.WriteLine("Enter Parking Status for Floor " + (i+1) + ":");

                for(int j = 0; j < slotsPerFloor; j++)
                {
                    arr[i,j] = int.Parse(Console.ReadLine());
                }
            }

            ParkingManagementValidator obj = new ParkingManagementValidator();
            Console.WriteLine(obj.EvaluateParkingAvailabiltity(arr, floorCount, slotsPerFloor));
        }
    }
}
