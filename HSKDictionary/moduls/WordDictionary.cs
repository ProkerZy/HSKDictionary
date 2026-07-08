using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace HSKDictionary.moduls
{
    public class WordDictionary
    {
        private List<Word> words;
        public static int TotalWordCount;
        public int Count
        {
            get
            {
                return words.Count;
            }
        }

        public WordDictionary()
        {
            words = new List<Word>();
        }

        public void AddWord(Word word)
        {

            if (string.IsNullOrEmpty(word.Chinese) || string.IsNullOrEmpty(word.Translation))
            {
                throw new ArgumentNullException("Слово должно содержать иероглифы и перевод");
            }
            else
            {
                words.Add(word);
                TotalWordCount++;
            }
            
        }
        public List<Word> GetWordByLevel (int level)
        {
            if (level < 1 || level > 6)
            {
                throw new ArgumentException("Уровень слова HSK должен быть в диапазоне от 1 до 6!");
            }
            else
            {
                List<Word> wordsByLevel = new();

                foreach (var word in words)
                {
                    if (word.HskLevel == level)
                    {
                        wordsByLevel.Add(word);
                    }
                }
                return wordsByLevel;
            }
        }
        public Word? SearchWord (string chinese)
        {
            if (string.IsNullOrEmpty(chinese))
            {
                return null;
            }

            Word word = words.FirstOrDefault(w => w.Chinese == chinese);

            if (string.IsNullOrEmpty(word.Chinese))
            {
                return null;  // ← Явно null, если не нашли
            }

            return word;

        }
        public void GetStatistics()
        {
            int hsk1 = words.Count(w => w.HskLevel == 1);
            int hsk2 = words.Count(w => w.HskLevel == 2);
            int hsk3 = words.Count(w => w.HskLevel == 3);
            int hsk4 = words.Count(w => w.HskLevel == 4);
            int hsk5 = words.Count(w => w.HskLevel == 5);
            int hsk6 = words.Count(w => w.HskLevel == 6);
            Console.WriteLine("=== Статистика словаря ===" +
                $"\nВсего слов в словаре: {Count}" +
                $"\nВсего слов создано в программе: {TotalWordCount}" +
                $"\nКоличество слов по уровням HSK:" +
                $"\nHSK 1: {hsk1}" +
                $"\nHSK 2: {hsk2}" +
                $"\nHSK 3: {hsk3}" +
                $"\nHSK 4: {hsk4}" +
                $"\nHSK 5: {hsk5}" +
                $"\nHSK 6: {hsk6}" +
                "\n=========================");


        }
        public void DisplayAllWords()
        {
            foreach(var word in words)
            {
                word.Display();
            }
        }

    }
}
