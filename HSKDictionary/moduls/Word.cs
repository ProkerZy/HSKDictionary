using System;
using System.Collections.Generic;
using System.Text;

namespace HSKDictionary.moduls
{
    public struct Word
    {
        private readonly string chinese;
        private readonly string? pinyin;
        private readonly string translation;
        private readonly int hskLevel;
        public int HskLevel
        {
            get { return hskLevel;  }
        }
        public string Chinese
        {
            get { return  chinese; }
        }
        public string? Pinyin
        {
            get { return pinyin; }
        }
        public string Translation
        {
            get { return translation; }
        }
        public Word(string chinese, string translation) : this(chinese, "", translation, 1)
        {
            
        }

        public Word(string chinese, string pinyin, string translation, int hskLevel)
        {
            if (hskLevel < 1 || hskLevel > 6)
            {
                this.hskLevel = 1;
            }
            else
            {
                this.hskLevel = hskLevel;
            }
            this.pinyin = pinyin;
            this.chinese = chinese;
            this.translation = translation;
        }

        public void Display()
        {
            if (string.IsNullOrEmpty(pinyin))
            {
                Console.WriteLine($"{chinese} - {translation} (HSK {hskLevel})");
            }
            else
            {
                Console.WriteLine($"{chinese} [{pinyin}] - {translation} (HSK {hskLevel})");
            }
            
        }
    }
}
