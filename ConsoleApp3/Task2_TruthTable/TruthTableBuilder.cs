using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3.Task2_TruthTable
{
    internal class TruthTableBuilder
    {
        public static void BuildTable(Func<bool, bool, bool> expression, string exprString)
        {
            Console.WriteLine($"A     B     | {exprString}");
            Console.WriteLine("-------------------");

            foreach (bool a in new[] { false, true })
                foreach (bool b in new[] { false, true })
                    Console.WriteLine($"{a,-5} {b,-5} | {expression(a, b)}");
        }

        public static void BuildTable3Vars(Func<bool, bool, bool, bool> expression, string exprString)
        {
            Console.WriteLine($"A     B     C     | {exprString}");
            Console.WriteLine("-------------------------");

            foreach (bool a in new[] { false, true })
                foreach (bool b in new[] { false, true })
                    foreach (bool c in new[] { false, true })
                        Console.WriteLine($"{a,-5} {b,-5} {c,-5} | {expression(a, b, c)}");
        }
    }
}
    

