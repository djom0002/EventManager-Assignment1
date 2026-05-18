using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace Lab2
{
    internal class Program
    {
        static IList<string> words = new List<string>();

        static void Main(string[] args)
        {
            string option;

            do
            {
                ShowMenu();
                option = Console.ReadLine()?.Trim().ToLower();

                try
                {
                    switch (option)
                    {
                        case "1":
                            words = ImportWords("Words.txt");
                            Console.WriteLine($"Imported {words.Count} words.");
                            break;

                        case "2":
                            RequireWords();
                            var bubbleTimer = Stopwatch.StartNew();
                            var bubbleSorted = BubbleSort(words);
                            bubbleTimer.Stop();
                            Console.WriteLine($"Bubble sort completed in {bubbleTimer.ElapsedMilliseconds} ms.");
                            break;

                        case "3":
                            RequireWords();
                            var linqTimer = Stopwatch.StartNew();
                            var linqSorted = LINQSort(words);
                            linqTimer.Stop();
                            Console.WriteLine($"LINQ sort completed in {linqTimer.ElapsedMilliseconds} ms.");
                            break;

                        case "4":
                            RequireWords();
                            Console.WriteLine($"Distinct words: {words.Distinct().Count()}");
                            break;

                        case "5":
                            RequireWords();
                            PrintWords(words.Take(10));
                            break;

                        case "6":
                            RequireWords();
                            var reversed = words.Select(w => new string(w.Reverse().ToArray()));
                            PrintWords(reversed);
                            break;

                        case "7":
                            RequireWords();
                            var endsWithA = words.Where(w => w.EndsWith("a", StringComparison.OrdinalIgnoreCase));
                            PrintWords(endsWithA);
                            Console.WriteLine($"Count: {endsWithA.Count()}");
                            break;

                        case "8":
                            RequireWords();
                            var startsWithM = words.Where(w => w.StartsWith("m", StringComparison.OrdinalIgnoreCase));
                            PrintWords(startsWithM);
                            Console.WriteLine($"Count: {startsWithM.Count()}");
                            break;

                        case "9":
                            RequireWords();
                            var longSWords = words.Where(w => w.Length > 5 && w.Contains("s", StringComparison.OrdinalIgnoreCase));
                            PrintWords(longSWords);
                            Console.WriteLine($"Count: {longSWords.Count()}");
                            break;

                        case "x":
                            Console.WriteLine("Goodbye.");
                            break;

                        default:
                            Console.WriteLine("Invalid option.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }

                Console.WriteLine();
            } while (option != "x");
        }

        static void ShowMenu()
        {
            Console.WriteLine("Choose an option:");
            Console.WriteLine("1 - Import Words from File");
            Console.WriteLine("2 - Bubble Sort words");
            Console.WriteLine("3 - LINQ/Lambda sort words");
            Console.WriteLine("4 - Count the distinct words");
            Console.WriteLine("5 - Take the first 10 words");
            Console.WriteLine("6 - Reverse each word and print the list");
            Console.WriteLine("7 - Get and display words that end with 'a' and display the count");
            Console.WriteLine("8 - Get and display words that start with 'm' and display the count");
            Console.WriteLine("9 - Get and display words that are more than 5 characters long and contain the letter 's' and display the count");
            Console.WriteLine("x - Exit");
            Console.Write("Select an option: ");
        }

        static IList<string> ImportWords(string path)
        {
            IList<string> importedWords = new List<string>();

            using StreamReader reader = new StreamReader(path);
            string? line;

            while ((line = reader.ReadLine()) != null)
            {
                string[] lineWords = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                foreach (string word in lineWords)
                {
                    importedWords.Add(word.Trim());
                }
            }

            return importedWords;
        }

        static IList<string> BubbleSort(IList<string> words)
        {
            IList<string> sortedWords = new List<string>(words);

            for (int i = 0; i < sortedWords.Count - 1; i++)
            {
                for (int j = 0; j < sortedWords.Count - i - 1; j++)
                {
                    if (string.Compare(sortedWords[j], sortedWords[j + 1], StringComparison.OrdinalIgnoreCase) > 0)
                    {
                        string temp = sortedWords[j];
                        sortedWords[j] = sortedWords[j + 1];
                        sortedWords[j + 1] = temp;
                    }
                }
            }

            return sortedWords;
        }

        static IList<string> LINQSort(IList<string> words)
        {
            return words.OrderBy(w => w).ToList();
        }

        static void RequireWords()
        {
            if (words.Count == 0)
            {
                throw new InvalidOperationException("Import words first using option 1.");
            }
        }

        static void PrintWords(IEnumerable<string> wordList)
        {
            foreach (string word in wordList)
            {
                Console.WriteLine(word);
            }
        }
    }
}
