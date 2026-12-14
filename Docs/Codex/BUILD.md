## 2026-12-14 · 瀑布換關修正

Unity 6000.6.0f1 在獨立副本執行 `unity run . -- -buildTarget WebGL -executeMethod OneMoreTime.EditorTools.WebBuilder.Build`。WebGL 版本 `3C7EAC391DE331E2`，0 errors、10 warnings，建置報告 134,243,992 bytes。已核對四個 Build 檔案的版本雜湊及首頁引用，瀏覽器驗證範圍見 TEST_REPORT.md。

本機輸出位於 `Artifacts/Web`，可執行 `python3 -m http.server 18745 --bind 127.0.0.1 --directory Artifacts/Web` 試玩。產物依 .gitignore 留在本機，未發布 itch.io。

## 2026-12-13 宅邸與遠端主線整合

Unity Pipeline WebGL F7E875AC34CF9364 建置成功，0 errors、6 warnings。含 Debug_Ability4，輸出至 Artifacts/Web，未發布。先前的 Manor ZIP 仍為整合前版本。

## 2026-12-13 第四區宅邸

Unity 6000.6.0f1 透過 Unity Pipeline 執行 OneMoreTime.EditorTools.CaveRoomBuilder.RebuildManor，再執行 OneMoreTime.EditorTools.WebBuilder.Build（WebGL）。版本 33D363AE3A976AF1，0 errors、5 warnings。Artifacts/Web 可用本機 HTTP 伺服器試玩。Artifacts/itch-release/Goat-Tower-Again-Manor-20261213.zip 通過 CRC 與逐檔 SHA-256 比對，詳見 Artifacts/QA/Manor/package.json。未發布。

## 2026-12-13 暫停選單與技能教學

Unity Pipeline WebGL 0B2D88449D2B6DEE 建置成功，0 errors、5 warnings。Artifacts/itch-release/Goat-Tower-Again-Pause-20261213.zip 通過 CRC 與逐檔 SHA-256 比對。未發布。

## 2026-12-13 音量設定

Unity Pipeline WebGL DEF76FDC0242E525 建置成功，0 errors、5 warnings。Artifacts/itch-release/Goat-Tower-Again-Volume-20261213.zip 通過 CRC 與逐檔 SHA-256 比對。未發布。

## 2026-12-13 洞窟配樂音量與水滴聲

WebGL 50497CB54FEFE35B，0 errors、5 warnings。Artifacts/itch-release/Goat-Tower-Again-Cave-Mix-20261213.zip 已驗證 CRC 與逐檔內容。

## 2026-12-13 洞窟配樂 Deep Stone Pulse

本機 WebGL 2D285C58F8F19792，0 errors、5 warnings。Artifacts/itch-release/Goat-Tower-Again-Deep-Stone-Pulse-20261213.zip 已驗證 CRC 及逐檔雜湊，見 Artifacts/QA/DeepStone/package.json。未發布。

## 2026-12-13 洞穴鏡頭即時跟隨

WebGL 151685F3E8DCC16A，0 errors、5 warnings。Artifacts/itch-release/Goat-Tower-Again-Direct-Camera-20261213.zip 已驗證 CRC 與逐檔內容，記錄見 Artifacts/QA/DirectCamera/package.json。

## 2026-12-13 逆流之晶石門修正

本機 Artifacts/Web 版本 29525797F824B635，Unity WebBuilder.Build 0 errors、5 warnings。未更新先前 ZIP。

## 2026-12-12 洞窟鏡頭修正

新版使用 WebBuilder.Build 重建，版本 154CABA41130FD19。ZIP 為 `Artifacts/itch-release/Goat-Tower-Again-Cave-Camera-20261212.zip`，CRC 與逐檔比對通過，SHA-256 `649602d0eddaa34012bd87a7e734b8613f4408f7f6947e77221c5c8c86ffadcf`。驗證記錄見 Artifacts/QA/CaveCamera/web.log、package.json。未發布或推送。

# 2026-12-12 洞穴六房 WebGL

Unity 6000.6.0f1 建置成功，0 errors、5 warnings。入口為 `Artifacts/Web/index.html`，執行 `python3 -m http.server 8793 --bind 127.0.0.1 -d Artifacts/Web` 後開啟 http://127.0.0.1:8793/ 。選五區選關，再點洞窟區名。未發布或推送。

- `Artifacts/itch-release/Goat-Tower-Again-Cave-20261212.zip`，80,742,224 bytes，版本 `8B09CA81C0434F40`，SHA-256 `2b0e930ed0e8340807ffe19cc8019cc38d3688a3a58208d5c17a719dcc3f3123`。
- 使用 `unity run "$PWD" --timeout 1200 --no-tail -- -buildTarget WebGL -executeMethod OneMoreTime.EditorTools.WebBuilder.Build`。將 index.html、Build/ 與 ThirdPartyNotices.txt 放在 ZIP 根層。CRC 及逐檔 SHA-256 與 Web 目錄相符。
- 證據見 Artifacts/QA/CavePolish 的 webRelease.log、package.json、browser-release.log 和 index.html。Chrome 有 Web Audio 載入時查詢音檔長度和 metadata 的訊息、URP 後處理 shader 警告和 favicon.ico 404。三個場景均量到環境音和操作音訊，未逐一聽辨所有音效。

# 2026-12-11 — 五區 Web 重建與推送準備

使用者追加授權「先重新建置，然後再 push」。本段取代下方舊日期段落的本輪不建 Web／不推送狀態；未授權更新 itch.io。

- PASS：真實 Unity 6000.6.0f1 WebBuilder.Build，最終 BuildReport Succeeded、0 errors／3 warnings。明確包含 19 場景：MainMenu、十二正式房、Ending 與五個能力／素材 Debug 場景；第五區仍未開放。
- PASS：Arc 瀏覽器載入本機新版 Web，主選單／五區列表、3-1 與 4-1 場景入口、3-1 移動／定格／錄影畫面／保存後播放提示、R 重試及 Esc 暫停／返回選單。此為限定操作抽查，未在瀏覽器完整通關十二房；未宣稱瀏覽器 Console 全無錯誤。
- PASS：ZIP CRC、全檔內容與 Web 目錄一致、載入檔案存在。交付 `Artifacts/itch-release/Goat-Tower-Again-Five-Areas-Web-20261211.zip`，79,907,197 bytes；SHA-256 `f823b1e788ac807bd1b88142e9a71fe36d05e05b433b6d3092c46d5520f0bc40`；版本 `FCB24457DC3A1388`。
- 原五區整合測試：PlayMode 79/79、EditMode 36/36；本次 Web 場景清單修正後再由真實 Editor 編譯建置。未重跑完整測試集。
- Git 已整合 origin/main 的地形素材包，.gitignore 保留雙方規則。提交僅含此次整合所需來源／場景／素材／文件；Recovery、既有 URP 全域設定變動、其他稽核文件與 ROOM_LAYOUTS 刪除保持本機原狀。

證據：`Artifacts/Logs/web-build.txt`、`Artifacts/QA/FiveAreasWeb-20261211/scenes.txt`、`package-validation.json`、`browser-smoke.json`、`staging-audit.json`。建置命令使用 Unity Pipeline `eval --detach` 執行 `OneMoreTime.EditorTools.WebBuilder.Build()`；打包命令 `python3 Tools/omt.py package-web`。預覽 `http://127.0.0.1:8775/`（本機伺服器需保持執行）。Web 產物放在本機 Artifacts，不納入 Git；公開網站維持原已發布版本。

---

> 已發布 2026-11-24 合併版：https://cpcap.itch.io/goat-tower-again 。本次 ZIP：Artifacts/itch-release/Goat-Tower-Again-Web-20261124.zip；0 build errors / 9 warnings。

> 2026-11-24 主線整合：MainMenu → 現有劇情 → Main_Room01–08 → Cave_Room01–07；WebBuilder 使用 SceneFlow.CampaignScenePaths。正式入口為 MainMenu.unity。預設按鍵 J 定格、長按 K 錄影／短按保存回溯與播放、W 互動、I 閃光、R 重試；兩章共用自訂設定。

> 2026-11-23 現行第二大關：Cave_Room01→07，選關可直接進第六／七房。新增場景、生成器及操作詳 [ROOMS_06_07.md](ROOMS_06_07.md)；以下日期段落保留歷史狀態。

# 2026-11-03 itch.io release

Published current fork HEAD ee84146 at https://cpcap.itch.io/goat-tower-again. Build command: `unity run '/Users/cpcap/Goat Game' --timeout 1800 --log-file '/Users/cpcap/Goat Game/Artifacts/Logs/itch-build-20261103.log' --no-tail -- -executeMethod OneMoreTime.EditorTools.WebBuilder.Build`. WebBuilder includes the new Main_Room01/02/03 and Main_LiftLanding.

Upload ZIP: `Artifacts/itch-release/Goat-Tower-Again-Web-20261103.zip` (40,182,500 bytes). Root index.html + Build/* + ThirdPartyNotices.txt. Package evidence and SHA-256: `Artifacts/Logs/itch-package-20261103.json`. Compression disabled by existing builder for itch compatibility. Existing 960x540 embed retained. Old September ZIP hidden, not deleted. See latest STATUS/TEST_REPORT for verification scope.

---

## 2026-10-31 記憶解謎更新

現行第一大關已加入ChapterMemory：定格庭院、雙影水閘、搭上昨天三種解謎，E/Q記憶、F年代、X互動。場景入口與生成器不變；詳CHAPTER_ONE.md及最新TEST_REPORT.md，以下為舊版歷史。

# 2026-10-31 第一大關更新

Unity 6000.6.0f1。直接開啟 Assets/_OneMoreTime/Scenes/Chapter01_EchoFoothills.unity 後 Play，或由 MainMenu 開始旅程。Tools > One More Time > Build Chapter One - Nostalgia 可重建自己的 Chapter One Managed 根物件，重建前自動備份場景。WebBuilder 已納入新場景，但 Artifacts/Web 尚未重新建置。Unity plugin CLI/Pipeline 為目前驗證入口。

---

# 2026-09-22 回魔法塔結尾

正式Web與ZIP已更新；同版本Unity獨立副本建置，0 errors／1 warning。Artifacts/Logs/tower-ending-build.txt。結尾預覽位於Artifacts/EndingPreview（非正式交付ZIP）。素材及提示詞見ENDING_CINEMATIC.md。

---

# 2026-09-22 能力自動示範建置

Web和ZIP已更新。本次因原Editor出現Temp檔案遺失，使用 /tmp/goat-ability-demo-validation 的Assets／Packages／ProjectSettings／Tools副本，以同版本Unity 6000.6.0f1建置，再複製Web回原專案。建置Succeeded、0 errors、1 warning；Artifacts/Logs/ability-demo-build.txt。原Editor未強制關閉，暫存檔提示仍未解決。

---

# 2026-09-22 結尾精簡版

Web/ZIP 已更新；27271716 bytes，SHA-256 `145f654032dc9e04f539f7a966a4088065fc17ca36b0f0eeb6cda667734bc4f6`。Editor 結尾畫面與回主選單確認 PASS。

---

# 2026-09-22 主選單圖像 logo 版

Web/ZIP 已更新；27273409 bytes，SHA-256 `b0122589b9ead00209033eb54579f5e4b92efc8ba3bc1f18600d1da4e24ae0f1`。主選單與說明視窗瀏覽器確認 PASS。Logo PNG／mask shader 都位於 Resources/Branding，保證 Web 包含。

---

# 2026-09-22 能力道具與時間軸版

Web/ZIP 更新；26710529 bytes；SHA-256 `9a9ee1e6b5d30f603b81a9cfcddc5fd54cc597058822ffbca97286f471df9755`。58測試 PASS、Web 互動與教學視覺確認，完整範圍見 TEST_REPORT。執行 python3 Tools/omt.py build-web，再 python3 Tools/omt.py package-web。資產自 Resources/Relics 載入，專用 importer 與 Unity 自動管理 metadata，不需重生場景。

---

# 2026-09-22 移除序章標示版

Web/ZIP 已更新；26583201 bytes；SHA-256 `964e9f616e4cac67d983886fd229e0f97316cf1afaab93b27da47bf2275480b4`。開場瀏覽器視覺確認 PASS。

---

# 2026-09-22 GTA / Goat Tower Again

Web/ZIP 已更新；26583358 bytes；SHA-256 `7f42f53c591a57f2dde736748c788405d377cd173ffc08db488562ec6f5d7ef5`。本機網址 http://127.0.0.1:8765/Web/ 。

---

# 2026-09-22 三塊 HUD 移除版

Web/ZIP 已更新；26583378 bytes，SHA-256 `8865d351ae803511375020fe1c1fbde8d5f0fd8f1207d716d9f08035524f2e47`。L01 遊玩／暫停畫面驗證 PASS。

---

# 2026-09-22 暫停標題精簡版

Web/ZIP 已更新；26585912 bytes，SHA-256 `24c9e8f0b0eb34b7fa8cf7d37b8c95407d870beb35e38b8b71d2546f77cd81f3`。暫停画面瀏覽器驗證 PASS。

---

# 2026-09-21 通關文案精簡版

Web/ZIP 已更新；26586246 bytes，SHA-256 `a9d442e81bf119a27c95c56f5f16f18fffcf0676ea0feaf419b9851e7a468ad4`。瀏覽器 L01 通關畫面確認 PASS；四關共用同一視窗。

---

# 2026-09-21 操作說明與名稱位置更新

Web/ZIP 已更新，瀏覽器視覺確認 PASS。ZIP 26586329 bytes，SHA-256 `c780069e04da834dd41ef926e9b35965ca5a4ffee84d277b4487abf909caeea3`。CRC 與逐檔一致 PASS；證據 ui-labels-*。

---

# 2026-09-21 主選單精簡版

Web/ZIP 已更新並驗證；26586585 bytes，SHA-256 `84e408cb6efea04584a42d1aedd9bcf204f8b6d7644db7b5111bcaa0fc1a57f5`。四塊指定 UI 移除，瀏覽器確認 PASS。

---

# 2026-09-21 三段開場版

Web/ZIP 已更新；26586713 bytes，SHA-256 `6aa18224cd550dc6fb9d728b0993b8b811d14b0def17f06c66725550b61a216d`。三段原文、無頁碼，逐頁 Web 驗證及進 L01 PASS。證據 story-three-*。

---

# 2026-09-21 地形裁切修正版

Web/ZIP 已重建：26586976 bytes；SHA-256 `80e9fb78e26948fd08604fd5cbca3d40824fce1368c1a9ba89a948bdf5e87159`。`python3 Tools/omt.py generate` 現在會同步更新地形 Texture 與 Sprite 的裁切及網格，並保留原 Sprite GUID。`validate` 增加地形完整覆蓋檢查。後段地形缺失是舊 Sprite 範圍問題，非關卡碰撞缺失。

證據：Artifacts/Logs/terrain-crop-*。最新網址仍為 http://127.0.0.1:8765/Web/ 。

---

# 2026-09-21 四關挑戰版

本機試玩：http://127.0.0.1:8765/Web/ 。起始：Assets/_OneMoreTime/Scenes/MainMenu.unity。四場景名稱沿用 L01_Freeze、L02_Pressure、L03_Trace、L04_Timing。

本次完整 Web 四關→Ending 已實測；42 PlayMode + 8 EditMode PASS。ZIP：26587086 bytes，SHA-256 `9fdfa03191845604016825813178b18be8266f26bf2548ef5a87df26ea42ffdf`，詳 Artifacts/Logs/redesign-package-validation.json。

一般重新生成仍用 `python3 Tools/omt.py generate`；要明確恢复本次四關預設（會先備份 Config），用 `python3 Tools/omt.py challenge-layouts` 或 Unity Tools → One More Time → Apply Four Challenge Layouts。此命令不應用於保留 Inspector 個人調整的普通重建。

建置工具以 Build 全部檔案的組合 SHA-256 作 query version，因此僅改地形／場景資料也會更新快取版本。外框保持 16:9，窄或高視窗留邊；不改遊戲控制和物理。

測試輔助頁 Artifacts/QA/browser.html 已使用新版四關正常輸入；舊第三關特殊時間軸不再用於 Play L03。輔助頁不包含於下載 ZIP。沒有發布或 push。

---

# 2026-09-21 開場劇情版

Web 與 ZIP 已更新；封包驗證 PASS，26580024 bytes，SHA-256 `fa4842bfc9ec5c3d28cd0203d1153ad6d4adfc375730d567e2a36ea5e9cba7e9`。起始 MainMenu → 五段開場 → L01；Enter／Space 推進，Esc 略過。來源 SVG 與生成肖像位於 Art/UI。命令：`python3 Tools/omt.py build-web`、`python3 Tools/omt.py package-web`。證據 opening-web-build.txt、opening-package-validation.json。

---

# 開啟、重建與交付

## Unity

沿用 Unity 6000.6.0f1 (f7f8ed4d1e24)。專案根目錄 /Users/cpcap/Goat Game。
起始場景 Assets/_OneMoreTime/Scenes/MainMenu.unity；四個 L0x 場景也可獨立 Play。

本機 Editor：/Applications/Unity/Hub/Editor/6000.6.0f1/Unity.app/Contents/MacOS/Unity。
Web 模組：/Applications/Unity/Hub/Editor/6000.6.0f1/PlaybackEngines/WebGLSupport。

## 命令

在專案根目錄執行：

```sh
python3 Tools/omt.py audit
python3 Tools/omt.py generate
python3 Tools/omt.py validate
python3 Tools/omt.py test --mode edit
python3 Tools/omt.py test --mode play
python3 Tools/omt.py build-web
python3 Tools/omt.py package-web
```

可用 UNITY_EDITOR 指向另一台機器上的同版本 Editor。Editor 已開啟時使用本專案 EditorBridge，腳本尚未編譯時等待 SHA256 版本一致；若 Unity Auto Refresh 未觸發，在 Assets → Refresh 重新整理。遇到編譯錯誤會逾時回傳非零，不假裝新版本已執行。不要同時送兩個命令。

未開啟時使用 -batchmode。測試使用 TestRunnerApi／-runTests 產生 Artifacts/Logs/*mode.xml，必須確認實際測試數大於 0、failed=0；命令派送成功不代表測試通過。

Unity 選單 Tools → One More Time 提供 Build or Update Demo、Validate Demo、Audit Assets、Open Playground、Open Animation Gallery、Build Web Demo。
生成範圍限 Assets/_OneMoreTime，關卡 OMT Managed root。重新生成前會將既有場景備份到 Artifacts/SceneBackups；已初始化的 LevelConfig 不重設手動調整的幾何。PlayerTuning 數值集中於 Config/PlayerTuning.asset。原有素材、SampleScene、套件版本與既有未提交差異保留。Unity Web 建置另會序列化 URP shader prefilter/runtime settings 及 PlayerSettings preloaded assets；新增 OMTWorld 圖層使用原先空白的第 8 層。

## Web

使用六個正式場景的明確陣列建置，排除 Dev_Playground 和測試 assemblies，不更換全專案 build scene 清單。輸出 Artifacts/Web；ZIP 根目錄為 index.html 與 Build/ 四個必要檔案。自訂滿版外框 Tools/web-shell.html 不依賴 TemplateData；打包排除該未使用目錄及所有 QA／測試。

```sh
python3 -m http.server 8765 --bind 127.0.0.1 --directory Artifacts/Web
```

瀏覽器開啟 http://127.0.0.1:8765/ 。不要直接雙擊 index.html。建置使用未壓縮檔，無需 Content-Encoding；首次建置 IL2CPP/wasm 較慢。完成狀態以 Artifacts/Logs/web-build.txt 與 TEST_REPORT.md 為準。

使用者可將 Artifacts/OneMoreTime-Web.zip 上傳 itch.io 的 HTML5 專案，選擇在瀏覽器執行，建議嵌入尺寸 960×540、允許全螢幕。此任務不登入、不發布、不推送 Git。

## 操作

A/D 或左右鍵移動；Space 跳躍，放開可短跳。E 保存定格並回起點；已有定格時再按 E 清除並回起點重新準備。第三關起 Q：開始錄製 → 保存並回起點 → 播放 → 清除並回起點。進關／重新準備都不自動錄製，需手動 Q；保留最近最多10秒及等待。R 保留已存記憶重試（尚未保存則清空錄製）。Esc/P 暫停、音量及回選單；不再提供重錄按鈕或確認視窗。過關後 Enter 下一關。

音樂 Pascal Belisle，Sunny Land 美術 ansimuz，字型 Noto Sans TC（SIL OFL）。來源與原始授權檔位置見 LICENSES.md。

## 本次產物

2026-09-21 手動E/Q版建置成功（耗時見web-build.txt）、0 errors、1 warning，Artifacts/Logs/web-build.txt。ZIP 25,798,809 bytes，SHA256 `b23bf621605fbb1efe93ed670bcca830c6148672b2386fa1205680083fbb83e0`。解壓、CRC、四個 index 引用、WASM magic 與逐檔雜湊比對通過；見 package-validation.json。

本次已啟動的預覽伺服器根目錄為 Artifacts，因此目前遊戲 URL 是 http://127.0.0.1:8765/Web/ 。若該伺服器仍在執行，不要重複佔用 8765；上方命令供重新啟動時使用。

純按鍵瀏覽器驗證頁：以 Artifacts 為 HTTP 根目錄時，開啟 /QA/browser.html。按 Enter 開始，依序使用各關 Play inputs，確認可見過關畫面後再 Enter。QA 只輸入方向、跳躍、E/Q/R/P，不注入遊戲狀態；L03 使用人工按鍵時間軸錄製，若第二跳太早可按 Retry L03 inputs 使用已通過的保留記憶重試時間軸；其他關依 solution-L0x.json。這些輔助檔不會進入 ZIP。

建置外框依WASM SHA256加入資源版本query，避免更新後混用瀏覽器中的舊framework／data與新WASM。


## 2026-11-21 洞窟獨立試玩入口

Editor 直接開 Assets/_OneMoreTime/Scenes/Cave/Cave_Select.unity 按 Play，或 MainMenu → Debug Mode → 09。重建：Tools → One More Time → Build Designer Cave Rooms。WebBuilder 的明確清單已加入 Cave_Select 與三個 Cave_Room 場景，但本次沒有重建既有 Web 成品。詳 [CAVE_ROOMS.md](CAVE_ROOMS.md)。

## 2026-11-21 第二大關五房

Editor Build Settings 與 WebBuilder 明確場景清單皆包含 Cave_Select 和 Cave_Room01–05。可從選關 Play 啟動整章；Web 成品未重建，瀏覽器 NOT RUN。BuildLaterRooms 僅生成第四／五房及選關，完整 Build 才生成五房。 詳 [CHAPTER_TWO.md](CHAPTER_TWO.md)。
