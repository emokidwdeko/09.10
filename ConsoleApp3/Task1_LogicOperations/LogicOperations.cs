using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3.Task1_LogicOperations
{
    internal class LogicOperations
    {
    
        
          
            public static bool AND(bool a, bool b) => a && b;
            public static bool OR(bool a, bool b) => a || b;
            public static bool NOT(bool a) => !a;
            public static bool Implication(bool a, bool b) => !a || b;
            public static bool Equivalence(bool a, bool b) => a == b;
        
    }

}

