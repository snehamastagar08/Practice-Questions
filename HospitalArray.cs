using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_M1
{
    public class HospitalBedAllocationValidator
    {
        public string EvaluateBedAvailability(int[,] hospitalBeds, int wardCount, int bedsPerWard)
        {
            if(hospitalBeds.Length == 0)
            {
                return "Invalid Input";
            }

            if(hospitalBeds.GetLength(0) != wardCount || hospitalBeds.GetLength(1) != bedsPerWard)
            {
                return "Invalid Input";
            }

            if(wardCount <= 0 || bedsPerWard <= 0)
            {
                return "Invalid Input";
            }

            int totalavailable = 0;
            int totaloccupied = 0;
            string result = "";
            string status = "";

            for (int i = 0; i < wardCount; i++)
            {
                int available = 0;
                int occupied = 0;

                for(int j = 0; j < bedsPerWard; j++)
                {
                    if (hospitalBeds[i,j] != 0 && hospitalBeds[i,j] != 1)
                    {
                        return "Invalid Input";
                    }

                    if (hospitalBeds[i,j] == 0)
                    {
                        available++;
                        totalavailable++;
                    }
                    else
                    {
                        occupied++;
                        totaloccupied++;
                    }
                }

                result += "Ward " + (i + 1) + ":\n";
                result += "Available Beds: " + available + "\n";
                result += "Occupied Beds: " + occupied + "\n";
            }
            if (totalavailable >= 1)
            {
                status += "Beds Available";
            }
            else
            {
                status += "Hospital Full";
            }
            result += "Overall Available Beds: " + totalavailable + "\n";
            result += "Overall Occupied Beds: " + totaloccupied + "\n";
            result += "Hospital Status: " + status + "\n";

            return result;
        }
    }
    public class HospitalArray
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Enter Number of Wards");
            int wardCount = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter Number of Beds per Ward");
            int bedsPerWard = int.Parse(Console.ReadLine());

            if(wardCount <= 0 ||  bedsPerWard <= 0)
            {
                Console.WriteLine("Invalid Input");
                return;
            }

            int[,] hospitalBeds = new int[wardCount, bedsPerWard];

            for(int i = 0; i < wardCount; i++)
            {
                Console.WriteLine("Enter Bed Status for Ward " + (i+1) + ":");

                for(int j = 0; j < bedsPerWard; j++)
                {
                    hospitalBeds[i,j] = int.Parse(Console.ReadLine());
                }
            }
            HospitalBedAllocationValidator obj = new HospitalBedAllocationValidator();
            Console.WriteLine(obj.EvaluateBedAvailability(hospitalBeds,wardCount,bedsPerWard));
        }
    }
}
