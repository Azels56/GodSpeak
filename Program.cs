using System;
using System.IO;
using System.Linq;

namespace GodSpeak
{
    public class Program
    {
        private const int DefaultWordCount = 30;

        public static int Main(string[] args)
        {
            int wordCount = DefaultWordCount;
            if (args.Length > 0 && (!int.TryParse(args[0], out wordCount) || wordCount <= 0))
            {
                Console.Error.WriteLine("Usage: GodSpeak [wordCount]");
                return 1;
            }

            string wordListPath = ResolveWordListPath();
            if (!File.Exists(wordListPath))
            {
                Console.Error.WriteLine($"Could not find HAPPY.txt at '{wordListPath}'.");
                return 1;
            }

            string[] godWords = File.ReadAllLines(wordListPath)
                .Select(line => line.Trim())
                .Where(line => line.Length > 0)
                .ToArray();

            if (godWords.Length == 0)
            {
                Console.Error.WriteLine("HAPPY.txt is empty.");
                return 1;
            }

            Console.Write("God says... ");
            for (int i = 0; i < wordCount; i++)
            {
                int index = Random.Shared.Next(godWords.Length);
                Console.Write(godWords[index]);
                if (i < wordCount - 1)
                {
                    Console.Write(' ');
                }
            }
            Console.WriteLine();

            return 0;
        }

        private static string ResolveWordListPath()
        {
            string basePath = Path.Combine(AppContext.BaseDirectory, "HAPPY.txt");
            if (File.Exists(basePath))
            {
                return basePath;
            }

            return Path.Combine(Directory.GetCurrentDirectory(), "HAPPY.txt");
        }
    }
}
