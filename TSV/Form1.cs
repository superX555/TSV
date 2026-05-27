using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
namespace TSV
{
    public partial class frmTSVFile : Form
    {
        /// <summary>
        /// 單字清單
        /// </summary>
        WordCollection _WordList = new WordCollection();
        public frmTSVFile()
        {
            InitializeComponent();
        }
        /// <summary>
        /// 更新 ListView 的內容
        /// </summary>
        private void UpdateListView()
        {
            lvwWord.BeginUpdate(); //暫停重繪
                                   // 清除 ListView 的所有項目
            lvwWord.Items.Clear();
            // 將 WordCollection 物件中的資料載入到 ListView 中
            foreach (WordItem item in _WordList)
            {
                // 建立 ListViewItem 物件
                ListViewItem lvi = new ListViewItem(item.Word);
                lvi.SubItems.Add(item.Phonogram);
                lvi.SubItems.Add(item.SoundPath);
                lvi.SubItems.Add(item.Explain);
                // 將 ListViewItem 物件加入到 ListView 中
                lvwWord.Items.Add(lvi);
            }
            lvwWord.EndUpdate(); //重繪;
        }
        private void tsmiOpen_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "TSV files (*.tsv)|*.tsv|Text files (*.txt)|*.txt|All files (*.*)|*.*";
                ofd.Title = "開啟檔案";
                // 設定初始目錄為程式所在目錄
                ofd.InitialDirectory = Application.StartupPath;

                DialogResult dr = ofd.ShowDialog(this);
                if (dr == DialogResult.OK)
                {
                    try
                    {
                        // 讀取檔案並且將每一行的資料放入字串陣列
                        string[] lines = File.ReadAllLines(ofd.FileName, Encoding.UTF8);
                        // 將字串陣列的資料載入到 WordCollection 物件中
                        _WordList.LoadFromStringArray(lines);
                        // 將 WordCollection 物件中的資料載入到 ListView 中
                        UpdateListView();

                        tsslMessage.Text = string.Format("已載入 {0} 筆資料", _WordList.Count);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(this, "讀取檔案失敗：" + ex.Message, "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void tsmiExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void tsmiAbout_Click(object sender, EventArgs e)
        {
            // 顯示關於視窗
            using (frmAbout about = new frmAbout())
            {
                about.ShowDialog(this);
            }
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
