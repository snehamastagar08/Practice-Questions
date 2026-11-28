using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Practice_M1
{
    public class ElectricityBillException : Exception
    {
        public ElectricityBillException (string message) : base (message)
        {

        }
    }
    public class ElectricityBillValidator
    {
        public string PayElectricityBill(int consumerNumber, double billAmount, double availableBalance)
        {
            if(consumerNumber <= 0)
            {
                throw new ElectricityBillException("Invalid consumer number");
            }

            if(billAmount <= 0 || availableBalance < 0)
            {
                throw new ElectricityBillException("Invalid payment details");
            }

            if(availableBalance < billAmount)
            {
                throw new ElectricityBillException("Invalid payment details");
            }
            double rembalance = availableBalance - billAmount;
            return "Electricity bill payment successfull. Remaining Balance: " + rembalance;
        }
    }
    public class ElectricityException
    {
        public static void Main(string[] args)
        {
            ElectricityBillValidator obj = new ElectricityBillValidator();
            try
            {
                Console.WriteLine("Enter Consumer Number:");
                int consumerNumber = int.Parse(Console.ReadLine());

                Console.WriteLine("Enter Bill Amount:");
                double billAmount = double.Parse(Console.ReadLine());

                Console.WriteLine("Enter Available Balance:");
                double availableBalance = double.Parse(Console.ReadLine());

                Console.WriteLine(obj.PayElectricityBill(consumerNumber, billAmount, availableBalance));
            }
            catch (ElectricityBillException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}
