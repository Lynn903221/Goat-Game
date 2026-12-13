# 第三大關粗像素岩材 — 2026-12-13

專案：/Users/Lynn/Documents/ChatGPT/遊戲/Goat-Game-level2-preview/；分支art/area02-preview；基準33387dc。
第三關三房六段的獨立美術覆蓋修訂，接續上一輪連續岩層；正式遊戲原場景仍未修改。

已完成：6種大岩塊／稀疏裂隙紋理，深藍灰／灰紫共用5色，減少碎石、細橫刻線與噪點。每種64×64px＝2×2u，32PPU、Point，先以16×16色塊規劃後整數像素展開，未使用模糊；1u仍是對齊基準，不把每格畫成獨立帶框石磚。共通XY邊緣確保任意接合。
岩層依世界位置使用固定seed分布，排除左右／上下相鄰同變體；不每次Play隨機。六種紋理直接填入前一輪完全相同的透明聯集，三房全部alpha逐pixel一致，通道、豎井、水池及下層路線留空完全保留。沒有重建地形輪廓或碰撞。

地面完整頂緣、薄石平台與洞頂岩塊同步簡化；24張新PNG＝6岩層＋6完整頂緣＋6薄頂緣＋6洞頂。完整／薄頂緣畫布2×1u，薄版可見0.375u。洞頂保留原Basalt2同尺寸、同alpha、同PPU／變換。完整頂緣與背景保留原中心pivot，薄頂緣保留原左下pivot；Unity範圍測試逐項對照一致。背景低對比岩壁也換成粗材質。
水晶／蘑菇／角色／門／道具與易碎平台狀態未重繪；新增頂緣／洞頂覆蓋為只讀CaveSkin，原物件與source scene完全保留。不是新增機關或玩法。

參考核對：實讀目前第一區Prefab（包含手調版本）所引用素材與32PPU來源、第一區既有實際保存畫面、第二區淺褐岩壁實際修訂畫面，以及第三區相同世界比例的Unity畫面。未切換第一區Editor或改其手調。第一區9筆Generated檔hash保持不變。第一二區來源與配色未改。

觀看：Unity已停在Assets/Area03ArtPreview/Area03_ArtPreview.unity的第三區實際房間巡覽。頂部3-1／3-2／3-3換房；WASD／方向鍵、Shift快移、中鍵拖曳、滾輪縮放、Home總覽、End回玩家、G格線、F6巡覽／玩家、F8正式原版／新美術。動畫／模擬可獨立暫停。
手調：Assets/Area03ArtPreview/Generated/Room01_Overlay.prefab、Room02_Overlay.prefab、Room03_Overlay.prefab。連續岩層物件仍是Continuous fixed rock strata / openings preserved；材質頂緣／洞頂在Coarse fixed-rock material overlays。新增圖源Assets/Area03ArtPreview/CoarseRockRevision/PNG；整房岩層圖仍在RockRevision/PNG，GUID未換。
Update Coarse Rock Material Only已套用時跳過，重複執行三Prefab／Library位元組相同；完整Build保留generated-guard手調檢查。不要刪除guard避開手調保護。此次僅補材質覆蓋，沒有完整重建其他外觀。生成入口已同步新材質，日後重建前仍需備份。

驗證：真實Unity6000.6.0f1編譯；最終12項PlayMode全部通過，包括原洞窟三房完整路線／黃晶倒播／狀態恢復／巡覽、岩層不遮路線，以及六紋理邊緣／固定分布、三房岩層與六洞頂精確alpha、新舊頂緣與背景Renderer bounds一致。既有Overlay物件TRS、啟用與元件資料比對，僅允許兩類岩材Sprite替換與新增材質層，無新Collider。
5015檔基線核對，變更僅Area03ArtPreview；第一二區、原遊戲場景／腳本、Packages與ProjectSettings均不變。更新前ZIP保留，未覆寫前兩輪輸出。ZIP CRC與hash清單已核對。
三房真實GPU總覽與近景共30張同鏡位前後圖。Before為上一輪已延伸岩層的細紋版本，After為本輪粗材質；不是正式原版／新美術比較。第三房兩邊均用既有迷霧檢視便於看材質，完成後恢復正常迷霧。六種岩層與混合拼貼圖另附。未做全自由探索支線／所有跳法長時間人工測試，視覺細節仍待使用者確認。

交付ZIP為此副本目前Area03ArtPreview的增量存檔，需先前已匯入的第三區／共用素材依賴，並非完整遊戲或獨立unitypackage。透明PNG可個別取用；ReviewOnly目錄是歷史對照、使用獨立GUID，不被liveLibrary引用。原始生成Atlas、提示詞、切片與有限色處理流程保存在Sources。保留所有原圖，不推送、不發布、不關閉Unity。
