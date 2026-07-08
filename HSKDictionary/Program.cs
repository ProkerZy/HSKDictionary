using HSKDictionary.moduls;
using System.Diagnostics.Tracing;

namespace HSKDictionary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("=== HSK Dictionary Manager ===\n");

            // 1. Создание слов
            Console.WriteLine("--- Создание слов ---");
            Word word1 = new Word("你好", "nǐ hǎo", "привет", 1);
            Word word2 = new Word("谢谢", "xièxie", "спасибо", 2);
            Word word3 = new Word("再见", "zàijiàn", "до свидания", 3);
            Word word4 = new Word("学习", "xuéxí", "учиться", 4);
            Word word5 = new Word("汉语", "hànyǔ", "китайский язык", 5);
            Word word6 = new Word("世界", "shìjiè", "мир", 2);
            Word word7 = new Word("朋友", "péngyou", "друг", 3);
            Word word8 = new Word("工作", "gōngzuò", "работа", 4);
            Word word9 = new Word("时间", "shíjiān", "время", 2);
            Word word10 = new Word("中国", "zhōngguó", "Китай", 1);

            word1.Display();
            word2.Display();
            word10.Display();

            // 2. Работа со словарем
            Console.WriteLine("\n--- Работа со словарем ---");
            WordDictionary dictionary = new WordDictionary();

            dictionary.AddWord(word1);
            dictionary.AddWord(word2);
            dictionary.AddWord(word3);
            dictionary.AddWord(word4);
            dictionary.AddWord(word5);
            dictionary.AddWord(word6);
            dictionary.AddWord(word7);
            dictionary.AddWord(word8);
            dictionary.AddWord(word9);
            dictionary.AddWord(word10);

            // 3. Статистика
            dictionary.GetStatistics();

            // 4. Поиск по уровню
            Console.WriteLine("\n--- Слова уровня HSK 2 ---");
            List<Word> hsk2Words = dictionary.GetWordByLevel(2);
            foreach (var word in hsk2Words)
            {
                word.Display();
            }

            // 5. Поиск конкретного слова
            Console.WriteLine("\n--- Поиск слова '你好' ---");
            Word? found = dictionary.SearchWord("你好");
            if (found != null)
            {
                Console.WriteLine($"Найдено: {found.Value.Chinese} [{found.Value.Pinyin}] - {found.Value.Translation}");
            }
            else
            {
                Console.WriteLine("Слово не найдено");
            }

            // 6. DictionaryHelper
            Console.WriteLine("\n--- Тест DictionaryHelper ---");
            Console.WriteLine($"'你好' содержит иероглифы: {DictionaryHelper.IsValidChinese("你好")}");
            Console.WriteLine($"'привет' содержит иероглифы: {DictionaryHelper.IsValidChinese("привет")}");

            Console.WriteLine("\n--- Описания уровней HSK ---");
            for (int i = 1; i <= 6; i++)
            {
                Console.WriteLine(DictionaryHelper.GetHskLevelDiscription(i));
            }

            // 7. ExtractChineseWords 
            Console.WriteLine("\n--- Извлечение китайских слов ---");
            string mixedText = "Привет 你好 мир 世界, я учу 汉语";
            Console.WriteLine($"Текст: {mixedText}");
            List<string> chineseWords = DictionaryHelper.ExtractChineseWords(mixedText);
            Console.WriteLine($"Найдено слов: {chineseWords.Count}");
            foreach (var word in chineseWords)
            {
                Console.WriteLine($"  - {word}");
            }

            // 8. Обработка ошибок 
            Console.WriteLine("\n--- Тест обработки ошибок ---");
            try
            {
                dictionary.GetWordByLevel(10);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Поймали ошибку: {ex.Message}");
            }

            Console.ReadKey();
        }
    }
}
