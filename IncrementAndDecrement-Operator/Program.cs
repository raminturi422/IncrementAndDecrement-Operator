using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IncrementAndDecrement_Operator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a number:");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Value of a: " + a);
            Console.WriteLine("Value of ++a: " + ++a); //Pre- increment
            Console.WriteLine("Value of a after pre-increment: " + a);
            Console.WriteLine("Value of a++: " + a++); //Post_increment
            Console.WriteLine("Value of a after post-increment: " + a);
            Console.WriteLine("Value of --a : " + --a); //Pre-decrement
            Console.WriteLine("Value of a after pre-decrement: " + a);
            Console.WriteLine("Value of a-- : " + a--); //Post-decrement
            Console.WriteLine("Value of a after post-decrement: " + a);
        }
    }
}
