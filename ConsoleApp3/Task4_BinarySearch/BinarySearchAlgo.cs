using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3.Task4_BinarySearch
{
    internal class BinarySearchAlgo
    {
        public static int BinarySearch(int[] array, int target)
        {
            int left = 0;
            int right = array.Length - 1;

            while (left <= right)
            {
                int mid = left + (right - left) / 2;

                if (array[mid] == target)
                    return mid;
                else if (array[mid] < target)
                    left = mid + 1;
                else
                    right = mid - 1;
            }

            return -1;
        }

        public static void CompareWithBuiltIn(int[] array, int target)
        {
            var watch = Stopwatch.StartNew();
            int customResult = BinarySearch(array, target);
            watch.Stop();
            long customTime = watch.ElapsedTicks;

            watch.Restart();
            int builtInResult = Array.BinarySearch(array, target);
            watch.Stop();
            long builtInTime = watch.ElapsedTicks;

            Console.WriteLine($"Кастомный поиск: {customTime} тиков");
            Console.WriteLine($"Встроенный поиск: {builtInTime} тиков");
            Console.WriteLine($"Результат: {(customResult == builtInResult ? "совпадает" : "различается")}");
        }
    }
}
