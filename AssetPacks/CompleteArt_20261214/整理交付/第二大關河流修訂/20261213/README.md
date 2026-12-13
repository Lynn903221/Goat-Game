# 第二大關河流修訂 — 2026-12-13

專案：Goat-Game-level2-preview；分支 art/area02-preview；基準33387dc。
範圍：Main_Room05／06／08，僅獨立美術預覽覆蓋。正式原場景仍未套用。

新增8種河流內部拼貼紋理、4種水面×4幀，32PPU、1u畫布、Point與共用接縫。水面實際厚度0.25u，透明補足。另40張延伸瀑布幀（原弧形瀑布素材衍生），共64張PNG。
河流維持原橫向範圍及水面高度，下緣延伸至各房有效底界以下16u（y=-19/-18/-17）；無限自由鏡頭仍可能找到素材底端，正常關卡範圍不再僅1–2格水深後留白。
18處背景瀑布（4／4／10）向下連接既有接收河面，保持上緣弧形與落水泡沫。未新增水流物理或改動碰撞、路線、機關。

入口：Assets/Area02ArtPreview/Area02_ArtPreview.unity。工具列2-1／2-2／2-3換房，WASD／方向鍵巡覽、Shift快移、中鍵拖曳、滾輪縮放、Home總覽、End回玩家、G格線；動畫與模擬可分別控制。F8比較正式原版與新美術。BeforeAfter圖是本輪修訂前／後的相同相機比較，不等同F8原版。
手調位置仍為Assets/Area02ArtPreview/Generated/Room05_Overlay.prefab、Room06_Overlay.prefab、Room08_Overlay.prefab。水體Tilemap可手動畫格，無碰撞；重建前備份，生成器有手調檢查。此次僅原地更新水體，未重新生成其他外觀。

實測：真實Unity GPU三房同鏡位12張圖；最終24項PlayMode測試全通過（拼接邊界、深度、18處連接、相機巡覽、既有移動及機關回歸）；重複更新三Prefab位元組不變。未重新跑全遊戲長時間通關。4245檔基線SHA核對，既存改動只在Area02ArtPreview，第三區／原遊戲檔案均未變；各房非水體物件簽章一致。

本ZIP為目前第二區覆蓋的增量存檔，還原至此33387dc素材已匯入的副本，並沿用先前第二區完整存檔依賴；不是整個遊戲或獨立unitypackage。ReviewOnly_BeforeWater為對照用舊Prefab，Unity獨立GUID，不被正式預覽引用。原始生成圖、提示詞、處理流程保存在Sources；執行順序process_art.py再refine_bodies.py。舊存檔未覆寫，不推送。
