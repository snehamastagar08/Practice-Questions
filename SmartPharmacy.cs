using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_M1
{
    public class Medicine
    {
        public static List<Medicine> MedicineList = new List<Medicine>();
        public int MedicineId { get; set; }
        public string MedicineName { get; set; }
        public string Category { get; set; }
        public int StockQuantity { get; set; }
        public int UnitPrice { get; set; }
    }
    public class SmartPharmacy
    {
        public void AddMedicine(int id, string name , string category, int stock, int price)
        {
            Medicine meds = new Medicine()
            {
                MedicineId = id,
                MedicineName = name,
                Category = category,
                StockQuantity = stock,
                UnitPrice = price
            };
            Medicine.MedicineList.Add(meds);
        }

        public List<Medicine> GetMedicinesByCategory(string category)
        {
            List<Medicine> result = new List<Medicine>();

            foreach(var item in Medicine.MedicineList)
            {
                if(item.Category == category)
                {
                    result.Add(item);
                }
            }
            return result;
        }

        public string CalculateBill(int id, int quantity)
        {
            Medicine found = null;

            foreach(var m in Medicine.MedicineList)
            {
                if(m.MedicineId == id)
                {
                    found = m;
                    break;
                }
            }

            if(found == null)
            {
                return "Medicine not found";
            }

            if(quantity <= 0)
            {
                return "Invalid quantity";
            }

            if(quantity > found.StockQuantity)
            {
                return "Insufficient stock";
            }
            double amount = found.UnitPrice * quantity;
            double discount = 0;
            string discountMessage = "";

            if(amount > 1000)
            {
                discount = 0.1;
                discountMessage =  "Bulk Discount";
            }

            else if(amount > 500)
            {
                discount = 0.05;
                discountMessage = "Standard Discount";
            }

            else if(amount <= 500)
            {
                discountMessage = "No Discount";
            }

            double final = amount - (amount * discount);

            return "Bill: " + discountMessage + ", Medicine: " + found.MedicineName + ", Quantity: " + quantity + ", Final Amount: " + final.ToString("F2");
        }

        public static void Main(string[] args)
        {
            SmartPharmacy obj = new SmartPharmacy();

            while(true)
            {
                Console.WriteLine("1.Add Medicine");
                Console.WriteLine("2.List by Category");
                Console.WriteLine("3.Calculate Bill");
                Console.WriteLine("4.Exit");
                Console.WriteLine("Enter your choice:");
                int choice = int.Parse(Console.ReadLine());

                if(choice == 1)
                {
                    Console.WriteLine("Enter Medicine Id:");
                    int id = int.Parse(Console.ReadLine());

                    Console.WriteLine("Enter Medicine Name:");
                    string name = Console.ReadLine();

                    Console.WriteLine("Enter Category:");
                    string category = Console.ReadLine();

                    Console.WriteLine("Enter Stock Quantity:");
                    int stock = int.Parse(Console.ReadLine());

                    Console.WriteLine("Enter Unit Price:");
                    int price = int.Parse(Console.ReadLine());

                    obj.AddMedicine(id, name, category, stock, price);

                    Console.WriteLine("Medicine record added successfully");
                }

                else if(choice == 2)
                {
                    Console.WriteLine("Enter Category");
                    string category = Console.ReadLine();

                    List<Medicine> ans = obj.GetMedicinesByCategory(category);

                    Console.WriteLine("ID");
                    Console.WriteLine("Name");
                    Console.WriteLine("Category");
                    Console.WriteLine("Stock");
                    Console.WriteLine("Price");

                    if (ans.Count > 1)
                    {
                        foreach(var item in ans)
                        {
                            Console.WriteLine(item.MedicineId);
                            Console.WriteLine(item.MedicineName);
                            Console.WriteLine(item.Category);
                            Console.WriteLine(item.StockQuantity);
                            Console.WriteLine(item.UnitPrice);
                        }
                    }
                    else
                    {
                        Console.WriteLine("No medicine found in category " + category);
                    }
                }

                else if(choice == 3)
                {
                    Console.WriteLine("Enter Medicine Id:");
                    int id = int.Parse(Console.ReadLine());

                    Console.WriteLine("Enter Quantity:");
                    int stock = int.Parse(Console.ReadLine());

                    Console.WriteLine(obj.CalculateBill( id,stock));
                }

                else
                {
                    Console.WriteLine("Exiting system. Goodbye!");
                    return;
                }
            }
        }
    }
}
