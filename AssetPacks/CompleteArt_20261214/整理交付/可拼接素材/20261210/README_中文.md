# 可拼接素材 1×1 單位包（2026-12-10）

## 三包用途
- Current：最新洞窟、宅邸、櫻花／雪地、山頂三色、山腳／河流，796 張 PNG。
- Historical：原始共用地形、木平台及舊水流／瀑布，99 張 PNG。歷史版獨立保留，請勿當作最新改版。
- Large：最新弧形瀑布及水潭，328 張 PNG，保留原大型尺寸、輪廓與 8fps 動畫，並非 1×1 合格項目。

## 使用
以 Unity 6000.6.0f1 製作。將需要的 .unitypackage 匯入專案；每包自帶 Shared 小型視覺元件與材質，可單獨使用。未含主角、家具、背景、NPC 或整案腳本依賴。
Assets/GoatTerrainModules/{Current,Historical,Large}/ 下含 PNG、Prefabs、Tiles、Animations（適用項目）及 Validation/ModuleChecks.unity。開啟其中一個檢查場景進入 Play，以畫面 Previous／Next 切頁；同時打開多個檢查場景會有多個相機，建議一次開一個。
Prefabs 可直接拖入；Tiles 是 TileBase，可在 1×1 Grid 的 Tilemap 使用。動畫只處理視覺；沒有碰撞、技能或天氣玩法。Animations 提供完整 Sprite 曲線；Prefab 使用共用時間相位的 ModuleAnimation 播放。動畫 Tile 使用原生 Tilemap 播放。

## 尺寸與拼接
Current 與 Historical 每張透明畫布皆 1×1 Unity 單位、Prefab scale=1、pivot=(0.5,0.5)。最新素材通常32 PPU；原始共用地形16 PPU；舊水流以310 PPU統一原309／310像素裁切差異。請依清單設定 PPU，不要一律改32。
薄地毯、草緣、水面保留原可見厚度，透明留白補滿格子；依原素材錨點置頂或置底。水面應放在水體上方相鄰格，不能拉伸填滿。
跨格素材按原像素密度拆分，__xN_yM 表示原構圖中的格子，座標從左下開始。請按清單 cellX/cellY、columns/rows 重組完整圖案後延伸；不能任選一片複雜岩壁就假設四向皆可重複。岸邊與角落按原遮罩身份選片；邊／端部按名稱使用。
山頂 Sunset／Sunrise／Night 已透過原 SpriteRenderer 與原材質烘入配色，不要再次加場景 tint。Night 草緣原設定 alpha=0，因此保留全透明版本。烘色為保持 Linear 專案原呈現，未重新設計色盤。
Large 保留原 PPU、pivot、像素尺寸，不能套用1×1縮放。Assemblies/ArcFall1～8.prefab 保留原 Body／Top／Crest／Impact 偏移；original-offsets.csv 說明組裝。Large PNG 與來源逐檔 SHA-256 相同。
所有原素材與舊場景引用保留；新產物在獨立目錄。未做模糊重採樣；已合格 PNG 直接複製，必要處僅切格、透明補齊或原材質烘色。壓實雪左右端由原塊外半與原中段內半逐像素拼接。

## 清單與版本
manifest.json／清單.csv 記錄來源、輸出、像素尺寸、PPU、世界尺寸、pivot、方向、版本、幀序與幀率、切格座標及來源／輸出雜湊。frame=-1 為靜態；動畫按 key 分組再以 frame 遞增播放，勿按檔名字典序推測。floor 三階段為完整／預警／碎裂的視覺順序；1fps展示不代表新增破壞機制。
PNG ZIP 不含 .meta，匯入時依清單設定；需要保留 Unity 正確引用請使用 .unitypackage。大型與歷史分包，不與最新1u計數混淆。
不包含青苔、樓梯、冰塊（留待下一輪）、家具、角色、整樹、獨立造型岩石及大型背景／粒子效果。

## 驗證範圍
詳見隨附驗證報告：Unity 實測世界尺寸、引用、Prefab scale；2×2／長條／邊角／端部／切格還原／薄水面與三階段動畫；原始尺寸弧形瀑布。水岸拓樸比對涵蓋2×2、L形、內角環與四幀，共21,120次合成接邊比較。這些不是所有任意地圖配置的窮舉。
匯入測試使用獨立乾淨專案，不改原遊戲主案；原專案保留開啟。其他 Unity 版本與渲染管線未逐一測試。
