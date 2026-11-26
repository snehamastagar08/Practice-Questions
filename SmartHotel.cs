using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_M1
{
    public class SmartHotel
    {
        public string ProcessGuestDetails(string first, string second)
        {
            foreach (char c in first)
            {
                if (!char.IsLetter(c))
                {
                    return "";
                }
            }

            foreach (char c in second)
            {
                if (!char.IsLetter(c))
                {
                    return "";
                }
            }

            if (string.IsNullOrEmpty(first) && string.IsNullOrEmpty(second))
            {
                return "";
            }


            if (second.Contains(first))
            {
                int n = first.Length;
                second = second.ToUpper();
                string remove = second.Replace(first, "");

                char[] str = remove.ToCharArray();
                Array.Reverse(str);

                return new string(str);
            }

            else
            {
                string combine = first + second;

                int vowel = 0;
                int consonant = 0;

                combine = combine.ToUpper();

                foreach (char c in combine)
                {
                    if ("AEIOU".Contains(c))
                    {
                        vowel++;
                    }
                    else if(!"AEIOU".Contains(c))
                    {
                        consonant++;
                    }
                }

                if (vowel > consonant)
                {
                    return "Premium Guest";
                }
                else if (vowel < consonant)
                {
                    return "Regular Guest";
                }
                else return "Special Guest";
            }
        }
        public static void Main(string[] args)
        {
            SmartHotel obj = new SmartHotel();

            Console.WriteLine("Enter the first name");
            string first = Console.ReadLine();

            Console.WriteLine("Enter the second name");
            string second = Console.ReadLine();

            string result = obj.ProcessGuestDetails(first, second);

            if (result == "")
            {
                Console.WriteLine("Invalid guest details");
            }
            else
            {
                Console.WriteLine("The guest category is - " + result);
            }
        }
    }
}
