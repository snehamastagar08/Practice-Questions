using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_M1
{
    public class EmployeeSalaryValidator
    {
        public double CalculateSalary(int employeeId, double basicSalary, double allowance, double deduction)
        {
            if(employeeId <= 0)
            {
                throw new EmployeeSalaryException("Invalid employee Id");
            }

            double total = basicSalary + allowance;

            if(basicSalary <= 0 || allowance <= 0 || deduction < 0)
            {
                throw new EmployeeSalaryException("Invalid salary details");
            }

            if(deduction > total)
            {
                throw new EmployeeSalaryException("Invalid salary details");
            }

            double final = total - deduction;
            return final;
        }
    }
    public class EmployeeSalaryException : Exception
    {
        public EmployeeSalaryException (string message) : base (message)
        {

        }
    }
    public class EmployeeException
    {
        public static void Main(string[] args)
        {
            EmployeeSalaryValidator obj = new EmployeeSalaryValidator();
            try
            {
                Console.WriteLine("Enter Employee ID:");
                int Id = int.Parse(Console.ReadLine());

                Console.WriteLine("Enter Basic Salary:");
                double basicSalary = double.Parse(Console.ReadLine());

                Console.WriteLine("Enter Allowance:");
                double allowance = double.Parse(Console.ReadLine());

                Console.WriteLine("Enter Deduction:");
                double deduction = double.Parse(Console.ReadLine());

                Console.WriteLine("Final Salary: " + obj.CalculateSalary(Id, basicSalary, allowance, deduction));
            }
            catch(EmployeeSalaryException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}
