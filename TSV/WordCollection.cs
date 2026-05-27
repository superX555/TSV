using System.Collections.ObjectModel;

namespace TSV
{
    internal class WordCollection : Collection<WordItem>
    {
        /// <summary>
        /// 從字串陣列載入資料
        /// </summary>
        /// <param name="lines">輸入的單字字串陣列</param>
        public void LoadFromStringArray(string[] lines)
        {
            // 每次開新檔案前先清除舊資料，避免重複累加
            this.Clear();

            if (lines == null)
            {
                return;
            }

            foreach (string line in lines)
            {
                WordItem item = new WordItem(line);

                // 跳過空白列或沒有單字的資料列
                if (item.IsValid)
                {
                    this.Add(item);
                }
            }
        }
    }
}
