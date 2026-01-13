using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3.Task5_BoyerMooreSearch
{
    internal class BoyerMooreSearch
    {
        public static List<int> Search(string text, string pattern, bool ignoreCase = false)
        {
            if (ignoreCase)
            {
                text = text.ToLower();
                pattern = pattern.ToLower();
            }

            var positions = new List<int>();
            int n = text.Length;
            int m = pattern.Length;

            if (m == 0) return positions;

            // Таблица смещений для "плохого символа"
            var badChar = new int[256];
            for (int i = 0; i < 256; i++)
                badChar[i] = -1;

            for (int i = 0; i < m; i++)
                badChar[(int)pattern[i]] = i;

            int shift = 0;
            while (shift <= n - m)
            {
                int j = m - 1;

                while (j >= 0 && pattern[j] == text[shift + j])
                    j--;

                if (j < 0)
                {
                    positions.Add(shift);
                    shift += (shift + m < n) ? m - badChar[text[shift + m]] : 1;
                }
                else
                {
                    shift += Math.Max(1, j - badChar[text[shift + j]]);
                }
            }

            return positions;
        }
    }
}
