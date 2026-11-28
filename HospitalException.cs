using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_M1
{
    public class MedicineStockException : Exception
    {
        public MedicineStockException (string message) : base (message)
        {

        }
    }
    public class MedicineStockValidator
    {
        public string DispenseMedicine(int medicineId, int availableStock, int requestedQuantity)
        {
            if(medicineId <= 0)
            {
                throw new MedicineStockException("Invalid medicine ID");
            }

            if(availableStock < 0 || requestedQuantity <= 0)
            {
                throw new MedicineStockException("Invalid medicine stock details");
            }

            if(requestedQuantity > availableStock)
            {
                throw new MedicineStockException("Invalid medicine stock details");
            }

            int remStock = availableStock - requestedQuantity;

            return "Medicine dispensed successfully. Remaining Stock: " + remStock;
        }
    }
    public class HospitalException
    {
        public static void Main(string[] args)
        {
            MedicineStockValidator obj = new MedicineStockValidator();

            try
            {
                Console.WriteLine("Enter Medicine Id:");
                int id = int.Parse(Console.ReadLine());

                Console.WriteLine("Enter Available Stock:");
                int available = int.Parse(Console.ReadLine());

                Console.WriteLine("Enter Requested Quantity:");
                int requested = int.Parse(Console.ReadLine());

                Console.WriteLine(obj.DispenseMedicine(id,available,requested));
            }

            catch(MedicineStockException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}
