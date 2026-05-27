using System;
using System.Linq;

namespace TSV
{
    internal class WordItem
    {
        public string Word { get; set; }
        public string Phonogram { get; set; }
        public string SoundPath { get; set; }
        public string Explain { get; set; }

        /// <summary>
        /// 判斷這筆資料是否可以顯示。
        /// </summary>
        public bool IsValid
        {
            get { return !string.IsNullOrWhiteSpace(Word); }
        }

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="str">單行的單字資料</param>
        public WordItem(string str)
        {
            Word = string.Empty;
            Phonogram = string.Empty;
            SoundPath = string.Empty;
            Explain = string.Empty;

            if (string.IsNullOrWhiteSpace(str))
            {
                return;
            }

            // TSV 檔案使用 Tab 分隔欄位
            string[] strLists = str.Split('\t');

            if (strLists.Length > 0)
            {
                Word = strLists[0].Trim();
            }

            if (strLists.Length > 1)
            {
                Phonogram = strLists[1].Trim();
            }

            if (strLists.Length > 2)
            {
                SoundPath = strLists[2].Trim();
            }

            if (strLists.Length > 3)
            {
                Explain = string.Join(Environment.NewLine, strLists.Skip(3)).Trim();
            }
        }

        /// <summary>
        /// 覆寫 ToString() 可將物件自動轉換為字串
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return Word;
        }
    }
}
