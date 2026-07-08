using System;
using System.Collections.Generic;
using System.Text;

namespace HSKDictionary.moduls
{
    public static class DictionaryHelper
    {
        public static bool IsValidChinese(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return false;
            }
            foreach (char c  in text)
            {
                if (c >= '\u4e00' &&  c <= '\u9fff')
                {
                    return true;
                }
            }
            return false;
        }

        public static string GetHskLevelDiscription(int level)
        {
            if (level < 1 || level > 6)
            {
                throw new ArgumentOutOfRangeException("Уровень слова HSK должен быть в диапазоне от 1 до 6!");
            }
            switch (level)
            {
                case 1:
                    return "HSK 1: 150 слов";
                case 2:
                    return "HSK 2: 300 слов (всего)";
                case 3:
                    return "HSK 3: 600 слов (всего)";
                case 4:
                    return "HSK 4: 1200 слов (всего)";
                case 5:
                    return "HSK 5: 2500 слов (всего)";
                case 6:
                    return "HSK 6: 5000+ слов (всего)";
                default:
                    throw new ArgumentOutOfRangeException("Уровень слова HSK должен быть в диапазоне от 1 до 6!");
            }

        }
        
        public static string FormatWordForDisplay(Word word)
        {
            if(string.IsNullOrEmpty(word.Pinyin))
            {
                return $"{word.Chinese} - {word.Translation} (HSK {word.HskLevel})";
            }
            else
            {
                return $"{word.Chinese} [{word.Pinyin}] - {word.Translation} (HSK {word.HskLevel})";
            }
        }
        public static List<string> ExtractChineseWords(string text)
        {

            List<string> words = new();

            StringBuilder str = new StringBuilder();

            if(string.IsNullOrEmpty(text))
            {
                throw new ArgumentNullException("Текст не может быть null или пустым");
            }
            foreach(char c  in text)
            {
                if(c>= '\u4e00' &&  c<= '\u9fff')
                {
                    str.Append(c);
                }
                else
                {
                    if (str.Length > 0)
                    {
                        words.Add(str.ToString());
                        str.Clear();
                    }
                }
            }
            if (str.Length > 0)
            {
                words.Add(str.ToString());
            }
            return words;
        }
    }
}
