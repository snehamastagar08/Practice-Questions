using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_M1
{
    public class SmartBank
    {
        public string ProcessSecurityCodes(string accountCode, string transactionCode)
        {
            int vowels = 0;
            int consonant = 0;

            foreach (char c in accountCode)
            {
                if(!char.IsLetter(c))
                {
                    return "";
                }

                if("AEIOUaeiou".Contains(c))
                {
                    vowels++;
                }

                else if(!"AEIOUaeiou".Contains(c))
                {
                    consonant++;
                }
            }

            foreach (char c in transactionCode)
            {
                if (!char.IsLetter(c))
                {
                    return "";
                }
            }
            string result = "";
            if(vowels >  consonant)
            {
                foreach(char c in accountCode)
                {
                    if("AEIOUaeiou".Contains(c))
                    {
                        result += "*";
                    }
                    else
                    {
                        result += c;
                    }
                }
                result = result.ToUpper();
            return result + " - " + vowels;
            }

            else
            {
                string combine = accountCode + transactionCode;
                combine = combine.ToUpper();

                int maxCount = 0;
                char maxchar = 'Z';

                foreach(char ch in combine)
                {
                    int count = 0;
                    
                    foreach (char c in combine)
                    {
                        if(ch == c)
                        {
                            count++;
                        }
                    }

                    if(count > maxCount)
                    {
                        maxCount = count;
                        maxchar = ch;
                    }
                    else if(count == maxCount && ch < maxchar)
                    {
                        maxchar = ch;
                    }
                }
                return maxchar + "-" + maxCount;
            }
        }
        public static void Main(string[] args)
        {
            SmartBank smartBank = new SmartBank();

            Console.WriteLine("Enter the account security code");
            string accountCode = Console.ReadLine();

            Console.WriteLine("Enter the transaction verification code");
            string transactionCode = Console.ReadLine();

            if(smartBank.ProcessSecurityCodes(accountCode, transactionCode) == "")
            {
                Console.WriteLine("Invalid security codes");
            }
            else
            {
                Console.WriteLine("The security code analysis result is - " + smartBank.ProcessSecurityCodes(accountCode,transactionCode));
            }
        }
    }
}
