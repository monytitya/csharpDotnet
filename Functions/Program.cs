using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Functions
{
    internal class Program
    {
        delegate int Operation(int a, int b);

        static int Add(int a, int b)
        {
            return a + b;
        }

        static int Multiply(int a, int b)
        {
            return a * b;
        }


        //static void Main(string[] args)
        //{
        //    // Using delegate to point to the Add method
        //    Operation op = Add;
        //    Console.WriteLine(op(20, 30));

        //    // Using delegate to point to the Multiply method
        //    op = Multiply;
        //    Console.WriteLine(op(50, 50));

        //    string name = "Mony";

        //    Console.WriteLine(name.ReverseText());
        //}
    }
}