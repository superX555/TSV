# TSV
TSV 單字檢視與管理系統 (TSV Word Viewer)
一個基於 Windows Forms (WinForms) 開發的輕量級單字清單檢視工具。本系統專為讀取與呈現 TSV (Tab-Separated Values, 頁籤分隔值) 或 .txt 格式的單字資料庫而設計，支援音標、音檔路徑及詳細釋義的解析與呈現。

核心功能
TSV / TXT 檔案匯入：支援標準 Tab 鍵分隔的文字檔案讀取（採用 UTF-8 編碼）。

多欄位資料解析：自動將每行資料解析為「單字」、「音標」、「音檔路徑」與「中文釋義」。

動態效能優化：在載入大量單字時，使用 BeginUpdate 與 EndUpdate 暫停重繪，優化 ListView 介面更新效能。

健全的容錯機制：

自動略過無效或空白的單字行。

當釋義欄位包含多餘的 Tab 分隔或換行時，系統會自動合併（string.Join），確保資料不遺失。

狀態回饋：成功載入檔案後，下方狀態列會即時回報總計載入的單字筆數。

系統架構與程式碼說明
本專案主要由以下幾個核心類別與表單組成：

1. 主表單 frmTSVFile
負責整體的 UI 介面互動。包含：

tsmiOpen_Click：呼叫 OpenFileDialog 開啟檔案，並利用 File.ReadAllLines 與 Encoding.UTF8 讀取資料。

UpdateListView：將單字集合轉換成 ListViewItem 物件，更新到畫面的 lvwWord 控制項中。

2. 單字模型 WordItem
負責單行文字的封裝與解析邏輯：

利用 str.Split('\t') 切割欄位。

提供 IsValid 屬性，防呆確保關鍵的「單字 (Word)」欄位不能為空。

覆寫 ToString() 方法，預設回傳單字本身的文字。


執行編譯後的應用程式。

點選功能表之「檔案」->「開啟舊檔」（或對應的 tsmiOpen 按鈕）。

選擇您準備好的 .tsv 或 .txt 檔案。

系統將會把單字清單整齊地呈現於主畫面的表格中，並在下方狀態列顯示「已載入 X 筆資料」。

若想查看系統資訊，可點選「說明」->「關於」。

<img width="747" height="488" alt="image" src="https://github.com/user-attachments/assets/435ba854-2202-4a92-8f51-8be116cada4f" />
