# 第二區瀑布美術實裝 — 2026-12-13
專案 /Users/Lynn/Documents/ChatGPT/遊戲/Goat-Game-level2-preview；分支 art/area02-preview；基準33387dc。
實際正式房間：Main_Room05 /06 /08。獨立入口Assets/Area02ArtPreview/Area02_ArtPreview.unity會載入這三個原有遊戲房間並掛載可編輯外觀，並非孤立素材展示。原正式MainMenu直接遊玩仍是原版；沒有改動正式場景檔，預覽入口與正式套用差異明確保留。

手調Assets/Area02ArtPreview/Generated/Room05_Overlay.prefab、Room06_Overlay.prefab、Room08_Overlay.prefab。Edit Mode開Prefab編輯，儲存後再Play；只移外觀不會改碰撞。不要把執行中玩家／機關狀態存回場景。重建工具比對generated-guard.json，偵測非原生成內容即拒絕，不能無聲覆蓋手調。若需要重建已手調版本，先另存Prefab與相依清單，再由後續明確工作處理，勿刪除保護檔規避。

操作：F6巡覽／玩家視角、F8原版／新美術；WASD或方向平移、Shift加速、中鍵拖曳、滾輪縮放、Home整房總覽、End回玩家、G格線、0恢復倍率。頂部房間2-1／2-2／2-3及區段清單可點選。模擬與新增水流動畫可分別暫停，可單步視覺。正式能力使用最新遊戲改鍵與暫停選單，不替換其輸入。

已建立獨立淺褐岩壁、草緣／木橋表面、山谷遠景、稀疏植被、分段不同寬弧形瀑布及對應上緣／撞擊水花，保留大型瀑布原PPU／跨格外形；不把瀑布強縮成1u。所有新增外觀零Collider／Rigidbody。原移動平台、破橋、壓板、木箱與升降機保持既有動態身份及功能。

## 實際驗證與限制
- Unity6000.6.0f1真實編譯、原生Prefab／場景建立及Play Mode22/22通過。包含三房自由相機／邊界／總覽／格線／切房、所有控制器恢復、動畫暫停單步與Input System輸入隔離。
- Main_Room06原版／新美術從相同模擬起點跑1000步，逐步位置誤差小於0.0001u。另實測Main_Room05既有正常跳台、Room06木箱漩渦、Room08入口實體跳躍；移動石像、回溯及機關單元回歸含於22項。不是完整三房通關紀錄。
- 舊RoomFiveLayout的shuttle登台路線fixture在未掛新美術的首輪也失敗，保留first-test-run.xml；未為讓舊fixture通過而修改玩家數值／平台位置／玩法。載入起點幀差曾造成A/B測試不穩，改為場景載入時關閉自動步進後已重新通過，最終以PlayMode-results.xml為準。
- 2757個外觀SpriteRenderer引用、104個原外觀隱藏路徑檢查通過，零新增Collider／Rigidbody，無缺失Script／Sprite／材質。保留原移動平台、破橋及正式機關身份；這些動態物件沒有硬換成靜止裝飾。
- Native重建手調保護實測：對新Room05_Overlay加入可辨修改，Build先拒絕，finally還原原字節；未寫入任何原房間。generated-guard.json記錄最新生成版本，後續Prefab手調會被保護。
- GPU實際Game畫面34張，三房共17鏡位原版／新美術對照，含完整房間總覽及局部。以真實Time.frameCount至少前進3幀隔開每次換狀態與截圖；34張hash不同，人工檢查房間標籤、角色／石像、機關與出口可讀。首次異步截圖錯位已隔離，不當最終證據。
- 196份已認可輸入PNG／切片參照，保留原GUID／PPU，移除109張本輪未使用的額外副本。來源見approved-assets.json，原圖仍在素材主案與舊素材包。
- 基準3512個Assets／Packages／ProjectSettings檔案中，只有EditorBuildSettings新增獨立預覽入口。Area01已有123個檔案逐檔SHA256未變，第一區手調原副本與第二區以外工作未修改。Unity自動VCS設定變更已復原。

未做完整第二區三房通關、實體鍵盤長時間人工試玩、Web／其他裝置／其他渲染管線驗證。工具鍵盤／滑鼠採Input System注入實測；一般路線採遊戲原生InputFrame固定步進。沒有新增水推人、溺水、謎題、玩家能力或修改既有暫停／改鍵。沒有push、PR或發布。

## 存檔與復原
輸出目錄有帶日期ZIP、SHA256SUMS、圖檔及完整證據。ZIP是33387dc基準之上的本輪新增／改動與相依說明，不是包含Library的整案備份。復原到另一份33387dc乾淨專案後再套用；不要盲目覆蓋後續手調。原副本與分支保持可繼續編輯，未建立遠端提交。


2026-12-13河流修訂：8種深水紋理、4種水面動畫、18處瀑布接河；詳AREA02_WATER_REVISION.md。第三區未變。
