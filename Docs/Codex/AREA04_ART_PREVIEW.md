# 第四大關宅邸美術預覽 — 2026-12-14

專案：/Users/Lynn/Documents/ChatGPT/遊戲/Goat-Game-level4-preview/
分支：art/area04-manor-preview；基準：917bcf6。這輪未commit／push／發布，未合併PR11。二三區與素材主案均未修改。

入口 Assets/Area04ArtPreview/Area04_ArtPreview.unity。Unity目前已Play載入實際Area04_Room01，停在巡覽／模擬暫停／素材動畫播放。正式MainMenu與原場景保持原版；只有此獨立入口注入換裝，不是孤立素材展示。
三房六段依最新版：Room01＝10.1斷梯書房、10.2水晶長廊、10.3垂霧廳；Room02＝11.1附身之影、11.2提線劇場；Room03＝12.1守門人的畫廊。

操作：頂部4-1／4-2／4-3換房，區段清單跳主要機關／畫作／出口；WASD或方向鍵平移、Shift快移、中鍵拖曳、滾輪縮放、Home總覽、End或F6回玩家、G格線、0恢復倍率，F8原版／新美術。模擬與素材動畫可各自暫停／播放，動畫可單步。暫隱迷霧僅為巡覽查看，不會解除原謎題，回玩家即恢復。

手調 Assets/Area04ArtPreview/Generated/Room01_Overlay.prefab、Room02_Overlay.prefab、Room03_Overlay.prefab。在Edit Mode開Prefab、修改並儲存後再Play；裝飾可移動，互動平台／吊燈視覺應保持和原碰撞相對對齊。實際碰撞與玩法仍在原Campaign場景，Overlay零Collider／Rigidbody。
Tools > One More Time > Area04 Art Preview > Build Independent Preview只生成本輪覆蓋；generated-guard.json比對三Prefab、Library與入口，偵測手調會拒絕，不得刪guard繞過。已驗證拒絕過期hash的重建。需要改寫生成基準時先備份手調，沒有自動把runtime角色／機關狀態存回原場景。

套用已完成素材：木地板、簡潔暗紅壁紙、護牆、梁柱、薄木平台、書櫃／櫥櫃、燭台／蛛網、破窗／月光、低干擾雨窗、水晶吊燈與落地殘片、附身平台／晶燈、滑輪／繩索、壓板、肖像與櫻花林領主畫。只保留57張本輪實際用到的PNG，來源／GUID沿用主案；沒有匯入素材主案的遊戲控制器，也沒有把二三區美術整包帶入。
只替換原關卡已存在的鬼魂／守門人，未新增NPC或對話。滑輪視覺跟隨原ManorLift端點與位移，舊線條只在新美術模式隱藏；吊燈讀原shake/falling/visible與旋轉，警示頂緣對應原站立／危險身份，落地殘片讀原配重狀態。附身非實體平台保留半透明與紅色警示，退散後顯示實體木面。沒有變更承載、倒數、碰撞、壓板索引、門與回溯規則。
雨窗16幀12fps、雨線已限制在窗洞圖層內。沒有自動閃電或實際光照事件，以免與玩家閃光／霧謎題混淆；月光只是低亮背景Sprite，不會驅霧。不是把未要求家具、壁爐或其他道具強塞進路線。

畫作依真正機關：底層三幅由左到右3、1、2，對應中／右／左踩板；分散三板依現有位置(-4,37)、(54,20)、(33,27)與原房間邊界投影到大畫，星旁標1／2／3，未使用舊示意三顆星層。數字使用可控像素圖層，與底畫使用相同畫布／比例，不放大成遮滿畫框的字。只在原reveals／clue anchor狀態啟用，原GUI數字僅在新美術模式以像素圖層替代；F8恢復原文字。GTA6與其他原提示／對話保留。

實際驗證 PASS：Unity6000.6.0f1編譯與原生Prefab／場景保存；最終10項PlayMode全部通過，包括三房既有完整InputFrame通關路線（含凍結、錄影、滑輪承載、七塊板與GTA6交付／轉場）、附身／閃光／暫停、綠階、錯誤順序、回溯恢復、新舊切換碰撞與狀態相同、長地板／牆板／門AABB對齊、站立面高度、繩索端點與舊線隱藏、巡覽輸入不穿透。
原生引用檢查：三房1522個SpriteRenderer、1214個只讀視覺綁定，無缺Sprite／材質／新增Collider；所有原有3518檔基線核對，Assets與Packages位元組不變。既存設定只有BuildSettings增加獨立入口，以及Unity自動VCS模式修改（未提交，非美術內容）。生成器的C#資產暫存參照卸載造成存檔清單空路徑問題已修復：改用確定管理路徑與重新載入資產，最終重建成功、guard完整且匹配；沒有刪除手調保護。
32張真實GPU原版／新美術同鏡位圖，含三房總覽與代表近景；另附正常關卡內暴雨窗圖。Room03視角1／2為暫時顯影與巡覽隱霧展示，拍攝後恢復原狀；真正閃光觸發另由測試驗證。未做長時間人工自由探索、所有另解／極端跳法、其他平台或Web建置。仍待使用者試玩細節。

實際畫面在本目錄實際畫面/，對照總圖為宅邸三房原版新美術對照.png。沒有重封素材整包或建立第四關ZIP；來源留在專案，可直接手調。輸出證據與SHA清單不代表獨立可匯入unitypackage。


## 2026-12-14 切房工具列修正

根因：QHD GameView 的編輯器影像縮放大於完整顯示倍率，畫面被裁切，左上工具列因而不可及；實際切房控制器與場景清單仍存在。

修正：只在獨立 Area04 預覽工具存在時，Editor 自動將 GameView 影像縮放維持完整顯示，世界相機仍可用滾輪縮放。工具列使用自己的 GUI 座標、顏色／啟用狀態並以 finally 還原；房間選擇固定上方，其他操作依寬度換行，區段可捲動／收起。PageUp 上一房、PageDown 下一房，僅巡覽模式有效；F6 回玩家，F8 原版／新美術。

實際驗證：Unity 原生 GameView IMGUI MouseDown／MouseUp 事件逐一點擊 4-2、4-3、4-1 成功；原版顯示下仍可點擊切房；每次載入僅一個巡覽控制器。Input System 按鍵事件經真實 PlayerLoop 驗證 PageDown／PageUp 成功。返回玩家時 AdjacentRoom 被拒絕，再進入巡覽正常。QHD 2560×1440 與窄直向 620×1158 真實畫面檢查；窄視窗 4-3 點擊成功、工具列換行且區段可見。暫時窄視窗已關閉，原 GameView 保留。

未重跑全流程玩法測試；本次未更改玩法、美術 Prefab 或素材，未重新生成／打包／推送。原場景無 dirty、無 Prefab Mode、執行中 Overlay 零 Prefab modifications 後才安全停止播放並編譯。

證據：Artifacts/Area04ArtPreview/room-switch-fixed-final.png、room-switch-narrow.png、room-switch-room3.png。
