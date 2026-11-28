using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualBasic;

namespace Practice_M1
{
    public class EmployeeAttendanceValidator
    {
        public string EvaluateEmployeeAttendance(int[,] attendanceRecords, int employeeCount, int workingDays)
        {
            if (attendanceRecords.Length == 0)
            {
                return "Invalid Input";
            }

            if (attendanceRecords.GetLength(0) != employeeCount || attendanceRecords.GetLength(1) != workingDays)
            {
                return "Invalid Input";
            }

            if (employeeCount <= 0 || workingDays <= 0)
            {
                return "Invalid Input";
            }

            int totalpresent = 0;
            int totalabsent = 0;

            string result = "";
            for (int i = 0; i < employeeCount; i++)
            {
                int present = 0;
                int absent = 0;

                for (int j = 0; j < workingDays; j++)
                {
                    if (attendanceRecords[i, j] != 0 && attendanceRecords[i, j] != 1)
                    {
                        return "Invalid Input";
                    }

                    if (attendanceRecords[i,j] == 0)
                    {
                        absent++;
                        totalabsent++;
                    }
                    else
                    {
                        present++;
                        totalpresent++;
                    }
                }

                string status = "";

                int percent = (present * 100) / workingDays;

                if(percent >= 75)
                {
                    status += "Eligible";
                }
                else
                {
                    status += "Not eligible";
                }

                result += "Employee: " + (i + 1) + "\n";
                result += "Present Days: " + present + "\n";
                result += "Absent Days: " + absent + "\n";
                result += "Attendance Percentage: " + percent + "%\n";
                result += "Attendance Status: " + status + "\n";
            }
            result += "Overall Present Records: " + totalpresent + "\n";
            result += "Overall Absent Records: " + totalabsent + "\n";
            return result;
        }
    }
        public class EmployeeAttendanceArray
        {
            public static void Main(string[] args)
            {
                Console.WriteLine("Enter Number of Employees:");
                int employeeCount = int.Parse(Console.ReadLine());

                Console.WriteLine("Enter Number of Working Days:");
                int workingDays = int.Parse(Console.ReadLine());

                if (employeeCount <= 0 || workingDays <= 0)
                {
                    Console.WriteLine("Invalid Input");
                    return;
                }

                int[,] attendanceRecords = new int[employeeCount, workingDays];

                for (int i = 0; i < employeeCount; i++)
                {
                    Console.WriteLine("Enter Attendance for Employee " + (i + 1) + ":");

                    for (int j = 0; j < workingDays; j++)
                    {
                        attendanceRecords[i, j] = int.Parse(Console.ReadLine());
                    }
                }

                EmployeeAttendanceValidator obj = new EmployeeAttendanceValidator();

                Console.WriteLine(obj.EvaluateEmployeeAttendance(attendanceRecords, employeeCount, workingDays));
            }
        }
    }

