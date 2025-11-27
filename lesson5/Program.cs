using System.Text.RegularExpressions;

namespace lesson5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string text = "Wow! This is my 1st tsest. Do you see number42? Yes! \r\n" +
                "Otto ran to room101. Anna loves level99. \r\n" +
                "Are you ready? No, I am not! \r\n" +
                "This sentence has no comma. But this one, definitely has a comma, right? \r\n" +
                "Hey! Look at Bob — he found 777 coins! \r\n" +
                "Is 12345 the longest digit-word? Maybe! \r\n" +
                "Otto said: \"Wow!\" Anna replied: \"Yes!\" \r\n" +
                "Final test. Done!";
            Console.WriteLine(text);
            Task1(text);
            Task2(text);
            Task3(text);
            Task4(text);
            Task5(text);
            Task6(text);
            Task7(text);
            Task8(text);

        }

        private static void Task1(string text)
        {
            Console.WriteLine("Task 1");
            string maxNumbers = "";
            string[] textWords = text.Split(' ', '.', '-', '!', ':', '?', '"');
            for (int i = 0; i < textWords.Length; i++)
            {
                bool succes = int.TryParse(textWords[i], out int result);
                if (succes == true && textWords[i].Length > maxNumbers.Length)
                {
                    maxNumbers = textWords[i];
                }
            }
            Console.WriteLine("max number: " + maxNumbers);
        }

        private static void Task2(string text)
        {
            Console.WriteLine("Task 2");
            int matches;
            string maxWord = "";
            string[] textWords = text.Split(' ', '.', '-', '!', ':', '?', '"');
            for (int i = 0; i < textWords.Length; i++)
            {
                if (textWords[i].Length > maxWord.Length)
                {
                    maxWord = textWords[i];
                }
            }
            Matches(maxWord, text, out matches);
            Console.WriteLine("matches of the biggest word: " + matches + " word: " + maxWord);
        }

        private static void Task3(string text)
        {
            Console.WriteLine("Task 3");
            Console.WriteLine(text.Replace("0", "zero").Replace("1", "one").Replace("2", "two").Replace("3", "three").Replace("4", "four").Replace("5", "five")
                .Replace("6", "six").Replace("7", "seven").Replace("8", "eight").Replace("9", "nine"));
        }

        private static void Task4(string text)
        {
            Console.WriteLine("Task 4");
            string[] textSentencis = text.Split('.', '\n');
            Console.WriteLine("\nquestion sentences:");
            foreach (string str in textSentencis)
            {
                if (str.Contains('?') == true)
                {
                    Console.WriteLine(str.Trim());
                }
            }
            Console.WriteLine("\nexclamation sentences:");
            foreach (string str in textSentencis)
                if (str.Contains('!') == true)
                {
                    Console.WriteLine(str.Trim());
                }
        }

        private static void Task5(string text)
        {
            Console.WriteLine("Task 5");
            List<string> listSentences = new List<string>();
            bool succes = true;
            string[] textSentences = text.Split('.', '!', '?', '\r', '\n');
            foreach (string sentences in textSentences)
            {
                foreach (char symbol in sentences)
                {
                    if (symbol == ',')
                    {
                        succes = false;
                        break;
                    }
                    else { succes = true; }
                }
                if (succes) { listSentences.Add(sentences); }
            }
            foreach (string sentences in listSentences)
            {
                Console.WriteLine(sentences);
            }
        }

        private static void Task6(string text)
        {
            Console.WriteLine("Task 6");
            List<string> listWords = new List<string>();
            string[] textWords = text.Split(' ', '.', '-', '!', ':', '?', '"', '\n', '\r');
            foreach (string word in textWords)
            {
                if (word == "") { continue; }
                if (word.Length > 1 && word.ToLower().First() == word.ToLower().Last()) { listWords.Add(word); }
            }
            foreach (string word in listWords)
            {
                Console.WriteLine(word);
            }
        }

        private static void Task7(string text)
        {
            Console.WriteLine("Task 7");
            int matches;
            Console.Write("write search text: ");
            string textSearch = Console.ReadLine();
            Matches(textSearch.ToLower(), text.ToLower(), out matches);
            Console.WriteLine("matches: " + matches);
        }

        private static void Task8(string text)
        {
            Console.WriteLine("Task 8");
            List<string> listWords = new List<string>();
            string[] textWords = text.Split(' ', '.', '-', '!', ':', '?', '"');
            foreach (string word in textWords)
            {
                if (IsPalindrom(word.ToLower())) listWords.Add(word);
            }
            Console.Write("palindrone: ");
            foreach (string word in listWords) { Console.Write(word + " "); }
        }

        static bool IsPalindrom(string word)
        {
            for (int i = 0; i < word.Length / 2; i++)
                if (word[i] != word[word.Length - 1 - i])
                    return false;
            return true;
        }
        private static int Matches(string textMatch, string text, out int countMatch)
        {
            countMatch = 0;
            Regex regex = new Regex(textMatch);
            MatchCollection matches = regex.Matches(text);
            return countMatch = matches.Count;
        }
    }
}
