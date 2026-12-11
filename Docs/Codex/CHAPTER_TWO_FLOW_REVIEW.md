# 第二大關完整順暢度檢查

2026-11-21。範圍為螢晶洞窟入口、五房完整路線、E/Q 準備與重試、石像、轉場、相機／HUD、終點。未改回聲山麓或舊四小關。檢查前已備份本功能與既有 tracked diff：`Artifacts/QA/ChapterTwoFlow-20261121/baseline/cave-before.tgz`、`tracked.patch`；未提交工作保留。

## 發現與修正

| 項目 | 檢查發現 | 已修正 |
|---|---|---|
| 第三房垂直彈射／落石 | 從起點連續走到 x54 蘑菇，角色在 (54.07,21.53) 撞上頭頂落石。原先清落石的分段 fixture 無法證明此處公平。原觸發範圍讓玩家離開安全平台才蓄勢 | 對 x54/y24.5、x64/y33.5、x55/y42.5 三顆落石將觸發距離改為6.5，讓旁邊安全平台可先引落再等候；保留落石、0.42秒蓄勢與 R 重置規則 |
| 第四房連續蘑菇鏈 | x72 落石正壓在自動彈射弧線；首次連續路線在 (73.39,39.52) 死亡，距前石像較遠，難以反應 | 將該落石及天花板移至x68，保留陷阱但避開必經弧線；沒有移除危險或改角色能力 |
| 落石可讀性與視野 | 蓄勢沒有視覺變化；第三房高處落石又被上方操作列遮住 | 蓄勢閃紅，重試還原顏色。相機的世界 viewport 預留頂部58 UI單位；第三房中段平滑往上取景，落石在提示列下方可見 |
| 顯示頓動 | CaveRoom 的山羊、錄影分身、相機直接跟50Hz物理位置顯示，渲染影格間沒有補間 | 只對山羊／啟用分身的 visual 與相機插值；物理、錄影、碰撞和承載仍同一固定時鐘。重生重置歷史，暫停／手動驗證／完成直接顯示當前狀態 |
| 操作與提示 | 前兩房沒說明自動彈射，第一房星光缺少定格流程提示；第三房低頂通道容易誤按跳躍；第五房錄左線後提示離開範圍消失，且從起點就顯示遙遠的終點門 | 補自動彈射、兩處定格、引落石與低頂通道提示；第五房啟動支架後左路仍保留錄影提示，石門 HUD 到末段才顯示。提示框縮短。踏板改白底金色，避免青色貼圖混色後不像金色 |

## 五房完整連續驗證

使用真實 Unity 6000.6.0f1 / Pipeline 0.7.0-exp.1。從 `CaveChapter.Start()` 的正式入口開始，每房以實際 `InputFrame` 駕駛，經各房真正的完成判定及0.8秒轉場進下一房。每房開始於場景 spawn；沒有 ResetAt、修改 checkpoint、預先引掉／關閉危險物或修改記憶資料。第三房透過實際站在安全平台等候落石；E/Q 的回石像屬正常玩法。

| 房間 | 完整路線結果 | 已知解法的輸入模擬秒數 |
|---|---|---|
| 1 蘑菇攀升 | PASS；兩次定格、清除／重返與出口 | 43.64 |
| 2 深層螢光 | PASS；全程蘑菇、青苔、脆台、折返 | 31.42 |
| 3 鐘乳石迴廊 | PASS；三個安全等待段、反向攀升、末段靜態上下刺通道 | 38.02 |
| 4 回聲高塔 | PASS；前段完整彈射、共鳴支架、5.78秒錄影、搭乘跳躍、下降到出口 | 43.10 |
| 5 螢火石門 | PASS；完整前段、右路定格支架、左路7.06秒錄影、右路穿門；六秒門剩2.06秒 | 37.20 |

最終狀態：第五房 Complete=true、ChapterMode=true、整章死亡0次。章節時鐘198.39秒（約3分18秒），包含場景進入後工具呼叫間的少量等待；上表是各房工具輸入步數乘0.02秒，不能混作人類初玩時長。這是知道解法的自動輸入驗證，不是人工鍵盤全程試玩。

證據：`chapter-start.json`、`chapter-room1.json`至`chapter-room5.json`、`chapter-transition1.json`至4、`chapter-complete.json`及原生`chapter-complete.png`。每房逐點日誌為`full-room1.txt`至5。初次失敗保留在`full-room3.json`、`full-room4.json`；實驗與最終結果分開保存。

## 其他驗證與限制

- PASS：CaveRoomTests 13/13，`cave-tests-final.json`。含原11項、新增安全平台引落／閃紅／鏡頭可見性，以及 visual 補間不移動碰撞體、不改錄影 pose、重生不跨房間插值。
- PASS：真實 Editor 編譯，`compile-final.json`；生成重跑與引用，`generation.json`／`generation.txt`，五房 Missing Script=0，物件數319/335/445/357/330一致。
- PASS：Game View 原生截圖抽查落石、提示、高塔與完成畫面。`stone-warning-final.png`與`tower-hint-final.png`為設定位置的視覺 fixture，不能當連續路線證據。實際渲染frame6→18，`warning-visual-final.json`／`frame-advance.json`；不是停在Play第1影格的截圖。
- PASS：最終`git diff --check`、Console groundTruth errors=0、compilationFailed=false。沒有清除使用者 Console。游標230之後有一筆CLI `unity status`相容性探測的「editor status 不存在」錯誤（舊Pipeline使用editor_status），保存於console-new-errors.json；不是關卡程式例外，未以清除Console掩蓋。最後呈現調整後重跑13項suite；沒有因相機/UI變更重跑整段路線或宣稱FPS改善。
- NOT RUN：完整人工鍵盤／第一次看到謎題的新手測試、實機效能與各螢幕比例、Web建置／瀏覽器。沒有推送、部署或發布。

第二房仍有較長的連續蘑菇鏈，第五房也有相似彈射組合；本次保留同學草圖的節奏，沒有擅自重做關卡結構。是否重複、提示是否足夠與六秒門對新手是否太緊，仍需真人試玩判斷。目前不能把自動解法零死亡解讀成初玩難度已驗收。

## 檔案與重現

- Runtime：`Assets/_OneMoreTime/Runtime/Cave/CaveRoom.cs`、`CaveHazard.cs`。
- 生成與場景：`Assets/_OneMoreTime/Editor/Cave/CaveRoomBuilder.cs`，`Scenes/Cave/Cave_Room03.unity`、04、05；場景修改透過Unity API保存，未手寫YAML。前三房未整批重建，僅第三房指定落石欄位更新。
- 測試：`Assets/_OneMoreTime/Tests/PlayMode/CaveRoomTests.cs`。
- 連續路線：`Tools/Cave/CaveFullRoute.cs`；一次性的既有場景調整工具`CaveFlowSceneTuning.cs`與生成器保持一致。
- 操作、工具與限制：`Tools/Cave/README.md`、`CHAPTER_TWO.md`。

使用 Unity plugin 的 using-unity、unity-cli、unity-pipeline；讀取與目前安裝版本相符的 Pipeline `commands/scripts.md`、`scenes.md`、`build-and-compilation.md`、`runtime.md`，並沿用既有 Input System／kinematic motor，未升級 Pipeline 或 Editor。
