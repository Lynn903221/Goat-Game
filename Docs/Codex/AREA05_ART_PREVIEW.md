# 雪原與櫻花林美術巡覽

以 e0fbd4f 的正式場景為底。在 Unity 6000.6.0f1 開啟 `Assets/Area05ArtPreview/Area05_ArtPreview.unity`，按 Play 進入 5-1。入口只用於本機預覽，正式選單不載入覆蓋。離開第五關三房時結束巡覽，沿用 Area05_SummitEnding。

- 點選 5-1、5-2、5-3 或巡覽時用 PageUp / PageDown。切房會重載該房。左欄可跳到濾鏡、水壩、瀑布等位置。
- WASD、方向鍵、中鍵拖動，Shift 加速。滾輪縮放，0 還原倍率，Home 整房，G 1u 格線。
- F8 原版與新版切換。模擬暫停時用 T 比較雪原及櫻花林，回玩家或啟動模擬會復原先前年代。F6 切換玩家與巡覽。玩家模式按遊戲設定操作，5-1 依流程取得濾鏡。
- 飄落播放控制只調整額外的雪花和花瓣，原有水面著色器仍依引擎時間播放。

## 調圖

先退出播放，在 Assets/Area05ArtPreview/Generated/Room01_Overlay.prefab 至 Room03_Overlay.prefab 編輯。Snow 與 Sakura 分層存放。Distant peaks 由相機驅動。FifthSkin 使用原場景的階層索引追蹤元件，移動圖像只改相對偏移。不要更動原場景階層。原有雪地與草地拼接、木橋與薄木台、鋼刺、蘑菇、風場、霧及瀑布泉眼沿用原物件。

第五區專用圖片取自素材主案 GoatFiveLevels/05_SnowSakura 與 GoatFifthUpdate。Editor/FifthBuilder.cs 可重建預覽，Editor/guard.txt 會比對三份 Prefab、預覽入口和資料檔的 SHA-256。發現手調即拒絕重建。請另存手調並直接編輯既有 Prefab。不要重建正式關卡。

5-2 的原始出水背景受到父物件縮放而偏離水口。預覽沿用原 A/B 狀態及水流材質，對齊對應冰柱的中心與尺寸。F8 切回原圖時保留原場景外觀。

## 驗證

Unity Test Runner 的 PlayMode 選 PreviewTests、FiveThreeFixTests 和 SpillwayTests。前者檢查巡覽與水口，後兩者檢查原遊戲相關機關。截圖在 Artifacts/Fifth，測試報告在 Artifacts/Area05ArtPreview。

## 重複材質與冰河

Strata 負責地表下方岩層。SurfaceMix 在預覽執行時替換雪草岸、結冰河面與深層、冰塊、冰地板、水壩、橋面、木平台及溪岸的圖片。調整這些紋理請查看 Runtime/SurfaceMix.cs，原始素材仍供 F8 對照。5-2 在 X=13、Y=-2、1 倍可比較冰河。修改前後畫面見 Artifacts/Materials/before.png 與 river.png。

RepeatedSurfacesPreserveRendererBounds 檢查三房分別 44、167、91 個圖像物件切換美術後的中心和尺寸。這些數字是物件數，一個物件可以包含多格。若新增平台，請核對並更新測試數量。
