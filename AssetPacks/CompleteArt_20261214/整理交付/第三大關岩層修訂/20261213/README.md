# 第三大關連續岩層修訂 — 2026-12-13

專案：/Users/Lynn/Documents/ChatGPT/遊戲/Goat-Game-level2-preview/；分支art/area02-preview；基準33387dc。
範圍：Campaign/Area03_Room01、02、03，共六段的獨立美術預覽。正式原場景未改；第一區與第二區保持原狀。

三房42處固定岩石／苔蘚地面下方改成連續深色岩層，隱藏46處舊Basalt0/1裝飾尖底／底座。原站立頂緣與裝飾完全保留。水晶、易碎及機關平台仍按原身份懸浮，未接長柱。
重用既有WallTile，32PPU、Point、無縮放，直接以相同像素密度拼成三張多格透明岩層圖；每房只有一個新增靜態圖層，沒有逐平台內邊框。填充至y=-20，房間原死亡／通行邊界不變。深處地層相連。
原版地形是單向薄碰撞平台，多處必須從下方穿過，不能全部實心填滿。圖層依三房實際既有通關／黃晶倒播路徑、每個下層平台頭部空間、蘑菇實際飛行至落點與水池留洞。上下路線交錯區仍保留薄岩棚／洞道開口，避免誤導為實牆；不是新增碰撞洞道或改玩法。

入口：Assets/Area03ArtPreview/Area03_ArtPreview.unity。頂部3-1／3-2／3-3切房；WASD／方向鍵、Shift快移、中鍵拖曳、滾輪縮放、Home總覽、End回玩家、G格線、F6巡覽／玩家、F8正式原版／新美術。模擬／純視覺動畫分開暫停。檢視迷霧區可用既有迷霧檢視控制，不會解除謎題。
手調：Assets/Area03ArtPreview/Generated/Room01_Overlay.prefab、Room02_Overlay.prefab、Room03_Overlay.prefab。新增物件「Continuous fixed rock strata / openings preserved」；透明輪廓在RockRevision/PNG的JoinedStrata圖。Prefab Mode儲存後再Play；不要將runtime玩家狀態存回。
Tools/One More Time/Area03 Art Preview/Update Fixed Rock Strata Only已套用時跳過，不會重建手調；完整Build仍有generated-guard手調保護，重建前備份，不能刪除guard繞過。生成入口已補上新岩層流程，但本輪沒有重建其他外觀。

實際驗證：Unity6000.6.0f1編譯完成；最終9項PlayMode測試全部通過（原8項三房完整路線、黃晶倒播、世界狀態恢復、巡覽／輸入／迷霧，以及新增岩層不遮實際路線檢查）。原通關路線測試維持零死亡。原有Overlay所有物件的位置／比例／啟用狀態／序列化元件及Sprite／材質引用逐一比對一致，只新增三個靜態岩層物件。無新Collider。重複Patch三Prefab bytes不變。
4980檔修改前基線核對，既存資產變更只在Area03ArtPreview；原遊戲來源、第二區全部資產、Packages與ProjectSettings未變。之前第三區輸出60筆hash未變。ZIP CRC及SHA256清單已檢查。
30張真實Unity GPU同鏡位截圖：每房一張總覽及四個代表近景，修訂前／後各一張。比較前是本輪尖底版，非F8正式原版。第三房照片開啟既有迷霧檢視便於看岩層，兩邊設定相同；最後Editor恢復正常迷霧。未做所有自由探索支線、跳法與長時間人工通關，仍待使用者試玩確認細節。

本ZIP為第三區目前覆蓋的增量存檔，需先前第三區素材／原副本依賴，不是完整遊戲或獨立unitypackage。修訂前Area03 ZIP另存，ReviewOnly_Before資產僅供差異核對，Unity產生獨立GUID，不被liveLibrary引用。RouteClearance為實際舊關卡路線量測資料，RockRouteProbe測試只採樣，不更動正式腳本。未推送、未發布、未關閉Unity。
