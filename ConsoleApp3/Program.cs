using ConsoleApp3.Task1_LogicOperations;
using ConsoleApp3.Task2_TruthTable;
using ConsoleApp3.Task3_TautologyChecker;
using ConsoleApp3.Task4_BinarySearch;
using ConsoleApp3.Task5_BoyerMooreSearch;
using ConsoleApp3.Task6_LogicalPuzzles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n=== Лабораторная работа по алгоритмам ===");
                Console.WriteLine("1. Логические операции");
                Console.WriteLine("2. Таблицы истинности");
                Console.WriteLine("3. Проверка на тавтологию");
                Console.WriteLine("4. Бинарный поиск");
                Console.WriteLine("5. Поиск Бойера-Мура");
                Console.WriteLine("6. Судоку");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите задание: ");

                if (int.TryParse(Console.ReadLine(), out int choice))
                {
                    switch (choice)
                    {
                        case 1: TestLogicOperations(); break;
                        case 2: TestTruthTable(); break;
                        case 3: TestTautology(); break;
                        case 4: TestBinarySearch(); break;
                        case 5: TestBoyerMoore(); break;
                        case 6: TestSudoku(); break;
                        case 0: return;
                        default: Console.WriteLine("Неверный выбор!"); break;
                    }
                }
                Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                Console.ReadKey();
            }
        }

        static void TestLogicOperations()
        {
            Console.WriteLine("\n=== Тестирование логических операций ===");

            bool a = true, b = false;

            Console.WriteLine($"a = {a}, b = {b}");
            Console.WriteLine($"AND(a, b) = {LogicOperations.AND(a, b)}");
            Console.WriteLine($"OR(a, b) = {LogicOperations.OR(a, b)}");
            Console.WriteLine($"NOT(a) = {LogicOperations.NOT(a)}");
            Console.WriteLine($"IMPLICATION(a, b) = {LogicOperations.Implication(a, b)}");
            Console.WriteLine($"EQUIVALENCE(a, b) = {LogicOperations.Equivalence(a, b)}");

            // Тест всех комбинаций
            Console.WriteLine("\nТаблица всех операций:");
            Console.WriteLine("a     b     | AND   OR    IMPL  EQUIV");
            Console.WriteLine("-------------------------------------");
            foreach (bool x in new[] { false, true })
                foreach (bool y in new[] { false, true })
                    Console.WriteLine($"{x,-5} {y,-5} | {LogicOperations.AND(x, y),-5} {LogicOperations.OR(x, y),-5} {LogicOperations.Implication(x, y),-5} {LogicOperations.Equivalence(x, y),-5}");
        }

        static void TestTruthTable()
        {
            Console.WriteLine("\n=== Построение таблиц истинности ===");

            // Пример 1: A AND B
            Console.WriteLine("\n1. A AND B:");
            TruthTableBuilder.BuildTable((a, b) => a && b, "A AND B");

            // Пример 2: A OR B
            Console.WriteLine("\n2. A OR B:");
            TruthTableBuilder.BuildTable((a, b) => a || b, "A OR B");

            // Пример 3: (A AND B) OR NOT C
            Console.WriteLine("\n3. (A AND B) OR NOT C:");
            TruthTableBuilder.BuildTable3Vars((a, b, c) => (a && b) || !c, "(A AND B) OR NOT C");
        }

        static void TestTautology()
        {
            Console.WriteLine("\n=== Проверка на тавтологию ===");

            // Тавтология: A OR NOT A
            Console.WriteLine($"A OR NOT A: {TautologyChecker.CheckExpression2Vars((a, b) => a || !a)}");

            // Противоречие: A AND NOT A  
            Console.WriteLine($"A AND NOT A: {TautologyChecker.CheckExpression2Vars((a, b) => a && !a)}");

            // Выполнимое: A AND B
            Console.WriteLine($"A AND B: {TautologyChecker.CheckExpression2Vars((a, b) => a && b)}");
        }

        static void TestBinarySearch()
        {
            Console.WriteLine("\n=== Бинарный поиск ===");

            // Генерация случайного массива
            Random rand = new Random();
            int[] array = new int[100];
            for (int i = 0; i < array.Length; i++)
                array[i] = rand.Next(1, 1000);

            Array.Sort(array);

            Console.WriteLine("Отсортированный массив (первые 10 элементов):");
            for (int i = 0; i < 10; i++)
                Console.Write(array[i] + " ");
            Console.WriteLine("...");

            Console.Write("Введите число для поиска: ");
            if (int.TryParse(Console.ReadLine(), out int target))
            {
                int result = BinarySearchAlgo.BinarySearch(array, target);
                if (result != -1)
                    Console.WriteLine($"Найдено на позиции: {result}");
                else
                    Console.WriteLine("Не найдено");

                // Сравнение со встроенным поиском
                Console.WriteLine("\nСравнение времени выполнения:");
                BinarySearchAlgo.CompareWithBuiltIn(array, target);
            }
        }

        static void TestBoyerMoore()
        {
            Console.WriteLine("\n=== Поиск Бойера-Мура ===");

            string text = "Hello World! This is a test text for Boyer-Moore algorithm.";
            string pattern = "text";

            Console.WriteLine($"Текст: {text}");
            Console.WriteLine($"Шаблон: {pattern}");

            var positions = BoyerMooreSearch.Search(text, pattern);
            Console.WriteLine($"Найдено в позициях: {string.Join(", ", positions)}");

            // Тест без учета регистра
            Console.WriteLine("\nПоиск 'world' без учета регистра:");
            positions = BoyerMooreSearch.Search(text, "world", ignoreCase: true);
            Console.WriteLine($"Найдено в позициях: {string.Join(", ", positions)}");
        }

        static void TestSudoku()
        {
            Console.WriteLine("\n=== Решение Судоку ===");

            int[,] board = {
            {5, 3, 0, 0, 7, 0, 0, 0, 0},
            {6, 0, 0, 1, 9, 5, 0, 0, 0},
            {0, 9, 8, 0, 0, 0, 0, 6, 0},
            {8, 0, 0, 0, 6, 0, 0, 0, 3},
            {4, 0, 0, 8, 0, 3, 0, 0, 1},
            {7, 0, 0, 0, 2, 0, 0, 0, 6},
            {0, 6, 0, 0, 0, 0, 2, 8, 0},
            {0, 0, 0, 4, 1, 9, 0, 0, 5},
            {0, 0, 0, 0, 8, 0, 0, 7, 9}
        };

            Console.WriteLine("Исходная доска:");
            PrintSudoku(board);

            if (SudokuSolver.Solve(board))
            {
                Console.WriteLine("\nРешенная доска:");
                PrintSudoku(board);
            }
            else
            {
                Console.WriteLine("Решение не найдено!");
            }
        }

        static void PrintSudoku(int[,] board)
        {
            for (int i = 0; i < 9; i++)
            {
                if (i % 3 == 0 && i != 0)
                    Console.WriteLine("------+-------+------");

                for (int j = 0; j < 9; j++)
                {
                    if (j % 3 == 0 && j != 0)
                        Console.Write("| ");
                    Console.Write(board[i, j] == 0 ? ". " : board[i, j] + " ");
                }
                Console.WriteLine();
            }
        }
    }

}
    
