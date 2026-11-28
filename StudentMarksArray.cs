using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualBasic;

namespace Practice_M1
{
    public class StudentMarksValidator
    {
        public string EvaluateStudentMarks(int[,] marks, int studentCount, int subjectcount)
        {
            if(marks.Length == 0)
            {
                return "Invalid Input";
            }
            
            if(marks.GetLength(0) != studentCount || marks.GetLength(1) != subjectcount)
            {
                return "Invalid Input";
            }

            for(int i = 0; i < studentCount; i++)
            {
                for(int j = 0; j < subjectcount; j++)
                {
                    if(marks[i,j] < 0 || marks[i,j] > 100)
                    {
                        return "Invalid Input";
                    }
                }
            }

            string result = "";

            for(int i = 0; i < studentCount; i++)
            {
                int totalmarks = 0;
                bool pass = true;

                for(int j = 0; j < subjectcount; j++)
                {
                    totalmarks += marks[i,j];

                    if(marks[i,j] < 40)
                    {
                        pass = false;
                    }
                }

                result += "Student " + (i + 1) + ":\n";
                result += "Total Marks: " + totalmarks + "\n";

                string msg = "";
                
                if(pass)
                {
                    msg += "Pass";
                }
                else
                {
                    msg += "Fail";
                }

                result += "Result: " + msg + "\n";
            }
            return result;
        }
    }
    public class StudentMarksArray
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Enter Number of Students:");
            int studentCount = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter Number of Subjects:");
            int subjectCount = int.Parse(Console.ReadLine());

            if(studentCount <= 0 || subjectCount <= 0)
            {
                Console.WriteLine("Invalid Input");
            }

            int[,] marks = new int[studentCount, subjectCount];

            for(int i = 0; i < studentCount; i++)
            {
                Console.WriteLine("Enter Marks for Student " + (i+1));

                for(int j = 0; j < subjectCount; j++)
                {
                    marks[i, j] = int.Parse(Console.ReadLine());
                }
            }

            StudentMarksValidator obj = new StudentMarksValidator();

            Console.WriteLine(obj.EvaluateStudentMarks(marks, studentCount, subjectCount));
        }
    }
}
