# 第一區美術套用預覽（2026-12-12）

基底：cpcap1214/Goat-Game main `67d5b3a`。專案為 `/Users/Lynn/Documents/ChatGPT/遊戲/Goat-Game-level1-preview/`，本地分支 `art/area01-foothill-preview`。原素材製作專案與既有ZIP未覆蓋；沒有push、PR或發布。

## 範圍與開啟

依最新版GameStructure.RoomScenes、SceneFlow及FIVE_AREAS，現行第一大關是森林三房：Main_Room01、Main_Room02、Main_Room03。歷史Chapter01_EchoFoothills、L01不是本次目標，第二區Main_Room05/06/08未改。
Unity6000.6.0f1開啟新副本，開 `Assets/Area01ArtPreview/Area01_ArtPreview.unity` 按Play。入口呼叫原有GameStructure.StartArea(1)，正常進入第一房；原有出口依序進第二、三房，新美術會跟隨載入。離開森林區／返回主選單後停止套用；直接從原MainMenu開啟仍為原版。
按F8或畫面左下的「查看原版／查看新美術」切換。同鏡位、同角色位置切換，不重置關卡或改記憶。主要操作仍用現行原遊戲鍵位（A/D、Space、J定格等），預覽按鈕不是新玩法。Unity目前保留在此入口開始的可玩第一房。

## 套用方式

三房原.unity檔案及所有原Assets／Packages檔案保持雜湊相同。僅新增獨立入口／資料庫／純渲染Overlay與必要素材，Build Settings只追加一個入口，原正式房順序及Enabled旗標保留。
使用12/12五關包中的初始河流／山腳來源，以及必要的共用草緣；最終39張來源貼圖。其餘匯入內容已精簡移除，不帶入其他區域、展示場景、家具角色系統或舊遊戲程序集。
地板表面、草緣、土岩立面、植被、天空、遠峰、森林與平原分層套用。一般拼接以1u原PPU取樣；原布局的非整數寬高邊界使用原貼圖裁切Sprite，不拉伸地形或更改原PPU。相鄰上下岩壁合併視覺外輪廓，避免在牆內畫出假的草地落腳面。
固定木平台換木板外觀，第三房既有14u高木步階加分層繩欄作木橋外觀；範圍不產生任何新支撐。所有Overlay無Collider2D／Rigidbody2D。移動／限時平台、壓板、閘門、升降機、拾取、石像與出口保留原功能與對比提示，不往機關上新增未知阻擋。
原三房沒有WaterFeature水域，新水流僅為較低的遠景河流，2fps四幀；不新增推動、溺水或任何水域判定。鏡頭原視野20u、邊界與角色調校保留；新背景只作景深跟隨。

## 本輪實測

真實Unity PlayMode **7/7 PASS**，見PlayMode結果.json。包含三房反覆切換時碰撞序列化／位置／旋轉／scale／調校／轉場設定不變，Overlay零碰撞；13個鏡位的原版／新美術對照；入口實際進Main_Room01、正常走入並觀察四個水動畫相位；既有第一房完整路線（含存檔、掉落重生、出口）；第三房既有升降載運／跳下及計時平台測試。
第二房以現行清除／真實落地門檻，從出生走到拾取、跳躍定格、落地再跳上分身、登5u高台並到存檔點，零死亡，沒有中途傳送。第二房後段9u斷崖未走完；第三房全高塔完整解法未宣稱完成，機關測試有隔離擺位。沒有測Web／其他裝置或全部十二房。
一個較舊的ShutterTests fixture期待空中定格後首次下降立即站上分身，已不符合最新版「新拍分身須真實落地」規則。原版與新美術執行該fixture皆在完全相同位置以相同訊息失敗，見legacy-room2-baseline.txt；本輪未改玩法迎合舊測試，另以現行操作完成到存檔點的路線驗證。
首輪自訂碰撞快照遇到兩個同名側牆，已加入實體識別修正測試鍵值；不是產品碰撞變動。最終7項重跑均通過。對照圖是實際Unity相機渲染，固定位置作美術比較；並不把對照擺位當作完整通關。

## 重建與回復

Unity選單 Tools > One More Time > Area01 Art Preview > Build Independent Preview。只重建新Overlay、資料庫與入口；不執行舊八房／整案生成器，不保存原房場景。來源清單在Editor/approved-assets.json，已改為專案內自包含。Play中或有未儲存場景時拒絕重建。已在精簡至39貼圖後實際重建並重測。
要看原作直接開原MainMenu，或在預覽按F8；要完整移除預覽可切回基底版本。原來源專案Goat-Game-main不需要任何回復。
