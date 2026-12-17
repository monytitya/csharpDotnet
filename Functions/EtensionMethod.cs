using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Functions
{
    public static class StringExtensions
    {
        //Extension method for string class
        public static string ReverseText(this string text)
        {
            char[] characters = text.ToCharArray();

            Array.Reverse(characters);

            return new string(characters);

        }
    }
    class Programs
    {
        static void Main()
        {
            string name = "Mony";

            Console.WriteLine(name.ReverseText());
        }
    }
}
