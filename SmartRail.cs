using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_M1
{
    public class SmartRail
    {
        public string ProcessPassengerDetails(string firstReference, string  secondReference)
        {
            if(string.IsNullOrEmpty(firstReference) && string.IsNullOrEmpty(secondReference))
            {
                return "";
            }

            foreach(char c in firstReference)
            {
                if(char.IsDigit(c))
                {
                    return "";
                }
                if(!char.IsLetter(c))
                {
                    return "";
                }
            }
            foreach (char c in secondReference)
            {
                if (char.IsDigit(c))
                {
                    return "";
                }
                if (!char.IsLetter(c))
                {
                    return "";
                }
            }
            bool duplicate = false;
            string result = "";

            for(int i = 0; i< firstReference.Length - 1; i++)
            {
                if (char.ToUpper(firstReference[i]) == char.ToUpper(firstReference[i + 1]))
                {
                    duplicate = true;
                    break;
                }
            }

            if(duplicate)
            {
                firstReference = firstReference.ToUpper();

                for (int i = 0; i < firstReference.Length; i++)
                {
                    if (i == 0 || firstReference[i] != firstReference[i-1])
                    {
                        result += firstReference[i];
                    }
                }
                int len = result.Length;
                return $"{result} - {len}";
            }
            else
            {
                string combine = firstReference + secondReference;
                combine = combine.ToUpper();

                int distinct = 0;
                int repeated = 0;

                for(int i = 0;i < combine.Length;i++)
                {
                    bool alreadyCounted = false;
                    for(int j = 0; j < i; j++)
                    {
                        if (combine[i] == combine[j])
                        {
                            alreadyCounted = true;
                            break;
                        }
                    }
                    if(!alreadyCounted)
                    {
                        distinct++;
                        int count = 0;
                        for (int j = 0; j < combine.Length; j++)
                        {
                            if (combine[i] == combine[j])
                            {
                                count++;
                            }
                        }
                        if(count > 1)
                        {
                            repeated++;
                        }
                    }
                }
                if(distinct > repeated)
                {
                    return "Unique Reference";
                }
                else
                {
                    return "Repeated Reference";
                }
            }
        }
        public static void Main(string[] args)
        {
            SmartRail obj = new SmartRail();

            Console.WriteLine("Enter the booking reference");
            string firstReference = Console.ReadLine();

            Console.WriteLine("Enter the ticket reference");
            string secondReference = Console.ReadLine();

            if(obj.ProcessPassengerDetails(firstReference,secondReference) == "")
            {
                Console.WriteLine("Invalid passenger details");
            }
            else
            {
                Console.WriteLine("The passenger reference status is - " + obj.ProcessPassengerDetails(firstReference,secondReference));
            }
        }
    }
}
