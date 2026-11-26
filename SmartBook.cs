using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_M1
{
    public class SmartBook
    {
        public string ProcessTransactionCodes(string firstCode, string secondCode)
        {
            //condition 1
            foreach(char c in firstCode)
            {
                if(!char.IsLetterOrDigit(char.ToUpper(c)) || !char.IsLetterOrDigit(char.ToLower(c)))
                {
                    return "";
                }
            }

            foreach(char c in secondCode)
            {
                if(!char.IsLetterOrDigit(char.ToUpper(c)) || !char.IsLetterOrDigit(char.ToLower(c)))
                {
                    return "";
                }
            }

            if(!(firstCode.Length >= 5 && firstCode.Length <=15))
            {
                return "";
            }

            if (!(secondCode.Length >= 5 && secondCode.Length <= 15))
            {
                return "";
            }

            if(string.IsNullOrEmpty(firstCode) && string.IsNullOrEmpty(secondCode))
            {
                return "";
            }

            //condition 2 - a

            bool hasdupliate = false;
            for(int i = 0; i < firstCode.Length - 1; i++)
            {
                if (char.ToUpper(firstCode[i]) == char.ToUpper(firstCode[i+1]))
                {
                    hasdupliate = true;
                    break;
                }
            }

            if (hasdupliate)
            {
                firstCode = firstCode.ToUpper();

                string digit = "";

                foreach (char c in firstCode)
                {
                    if (char.IsDigit(c))
                    {
                        digit += "#";
                    }
                    else
                    {
                        digit += c;
                    }
                }

                string final = "";

                for (int i = 0; i < digit.Length; i++)
                {
                    if (i == 0 || digit[i] != digit[i-1])
                    {
                        final += digit[i];
                    }
                }
                return final;
            }
            else
            {
                int combineLength = firstCode.Length + secondCode.Length;
                int len = secondCode.Length - 1;

                int sum = (int)secondCode[0] + (int)secondCode[len];

                if (combineLength >= 20 && sum <= 150)
                {
                    return "High Risk Transaction";
                }
                else if (combineLength < 20 && sum > 150)
                {
                    return "Verified Transaction";
                }
                else return "Normal Transaction";
            }
        }
        public static void Main(string[] args)
        {
            SmartBook obj = new SmartBook();

            Console.WriteLine("Enter the first transaction code");
            string firstCode = Console.ReadLine();

            Console.WriteLine("Enter the second transaction code");
            string secondCode = Console.ReadLine();

            if(obj.ProcessTransactionCodes(firstCode,secondCode)=="")
            {
                Console.WriteLine("Invalid transaction details");
            }
            else
            {
                Console.WriteLine("The transaction status is - " + obj.ProcessTransactionCodes(firstCode,secondCode));
            }
        }
    }
}
