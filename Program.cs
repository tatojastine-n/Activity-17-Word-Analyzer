using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Word_Analyzer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> sentences = new List<string>();
            List<string> uniqueWords = new List<string>();

            Console.WriteLine("Enter 5 different sentences:");

            for (int i = 0; i < 5; i++)
            {
                Console.Write($"Sentence {i + 1}: ");
                string sentence = Console.ReadLine().Trim();
                if (string.IsNullOrWhiteSpace(sentence))
                {
                    Console.WriteLine("Sentence cannot be empty. Please try again.");
                    i--; 
                    continue;
                }
                sentences.Add(sentence);
            }
            foreach (string sentence in sentences)
            {
                string[] words = sentence.Split(new[] { ' ', '.', ',', '!', '?', ';', ':' },
                                              StringSplitOptions.RemoveEmptyEntries);

                foreach (string word in words)
                {
                    string lowercaseWord = word.ToLower();

                    if (!uniqueWords.Contains(lowercaseWord))
                    {
                        uniqueWords.Add(lowercaseWord);
                    }
                }
            }
            uniqueWords.Sort();

            Console.WriteLine($"\nTotal unique words: {uniqueWords.Count}");
            Console.WriteLine("Sorted list of unique words:");
            foreach (string word in uniqueWords)
            {
                Console.WriteLine(word);
            }
        }
    }
}
