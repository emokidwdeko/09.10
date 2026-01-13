using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3.Task3_TautologyChecker
{
    internal class TautologyChecker
    {
        public static string CheckExpression2Vars(Func<bool, bool, bool> expression)
        {
            bool allTrue = true;
            bool allFalse = true;

            foreach (bool a in new[] { false, true })
                foreach (bool b in new[] { false, true })
                {
                    bool result = expression(a, b);
                    allTrue &= result;
                    allFalse &= !result;
                }

            if (allTrue) return "Тавтология";
            if (allFalse) return "Противоречие";
            return "Выполнимое";
        }
    }
}
