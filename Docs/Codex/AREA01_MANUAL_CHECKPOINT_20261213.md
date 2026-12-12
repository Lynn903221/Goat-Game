# 第一大關＋美術巡覽機制存檔 2026-12-13

專案：/Users/Lynn/Documents/ChatGPT/遊戲/Goat-Game-level1-preview/
素材主案：/Users/Lynn/Documents/ChatGPT/遊戲/Goat-Game-main/
分支：art/area01-foothill-preview；基準：4b660a6（巡覽）／be76f09（美術）／67d5b3a（正式來源）。

開始時系統行程檢查未見 Unity Editor，無UnityLockfile，Pipeline回報EDITOR_NOT_RUNNING；沒有可保存的執行中場景、Prefab Mode或dirty內容。這是磁碟狀態存檔，沒有聲稱恢復先前已關閉Editor中未保存的記憶體。

發現Room01_Overlay、Room03_Overlay已手動修改，包含SpriteRenderer色彩、Transform位置及物件增刪；直接保留磁碟內容，不重建、不重新排版、不把玩家runtime狀態存回場景。逐檔SHA256及元件增刪摘要見同名JSON。Room02與原正式三房保留。VersionControlSettings額外差異也保存在ZIP，但不與美術提交混合。

還原：將正式存檔ZIP解壓到新資料夾，Unity6000.6.0f1開啟；Library/Temp/Logs/.git等未納入，Unity自行重建快取。開Assets/Area01ArtPreview/Area01_ArtPreview.unity按Play，F6巡覽/玩家、Home總覽、WASD/中鍵移動、滾輪縮放、G格線、F8原版對照。Room01/02/03_Overlay在Generated目錄，可停止播放後進Prefab Mode繼續手調並Save。不要執行Build Independent Preview，它會重建並覆寫手調；如需重建，先另存版本再比對。

先前10/10驗證是巡覽實作時的結果，本存檔未宣稱再次驗證手調後通關。無push/PR/發布。
