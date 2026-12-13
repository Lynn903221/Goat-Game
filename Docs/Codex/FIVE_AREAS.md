## Latest availability — 2026-12-13

There are now **15 main-room layouts plus a separate summit ending scene**: Areas 1–4 have three each; Area 5 has **5-1, 5-2 and full-layout 5-3**. Area 5-1 introduces the Past Lens through an E interaction at a buried snow-pile glimmer, switching present tundra and past sakura terrain/background. It retains all four earlier abilities. 4-3 leads to 5-1, then 5-2 (Frozen Dam); 5-2 now leads into 5-3, also selectable in Debug; its upper cloud exit now leads to Area05_SummitEnding, a permanently past sakura/sunset final-photo scene. Full gameplay validation remains outstanding. The past-only A/B dam plate responds to past recordings even while hidden in present view. The five dedicated Debug_Ability scenes include a dedicated Photoflash lab. The historical integration notes below describe the previous 12-room release, not current availability.

# 2026-12-13 第四區宅邸

本節取代下方舊版第四區說明。從 9.2 離開會進入 10.1。主選單「五區選關 / 玩法測試」第二頁可選「4 宅邸」連玩或選 4-1、4-2、4-3 單獨練習。入場已有閃光、定格、錄影、倒放與暫停。預設 I 閃光、J 定格、K 錄放、W 互動、下加跳穿過單向平台。

| 場景 | 房間 | 路線 |
|---|---|---|
| Area04_Room01 | 10.1 斷梯書房、10.2 水晶長廊、10.3 垂霧廳 | 從斷梯往左走，踏書櫃上樓。在星光下定格，跨過吊燈，閃光驅霧。10.2 中途沒有存檔點。 |
| Area04_Room02 | 11.1 附身之影、11.2 提線劇場 | 躲開紅吊燈，閃光讓鬼魂放下平台。靠近第一座滑輪左上方，引落吊燈，再走到右側搭梯。第二座先錄下自己踩上左側藍吊燈的路，保存後站到右梯播放。終點先避開四盞燈，讓鬼魂附身紅門。 |
| Area04_Room03 | 12.1 守門人的畫廊 | 閃光讀畫，依中、右、左踩底層金板。上樓往右上找守門人。左側霧後有地圖，依左上、右側、上方踩三板。錄下前往上方金板的路，在左側播放並攀爬限時綠階。回紫門取 GTA6，交給右上方的守門人。主線完成後前往 5-1。單房練習可回選關。 |

Unity 選單 Tools > One More Time > Rebuild manor 只重建三個宅邸場景的 Five Area Managed 根節點。場景位於 Assets/_OneMoreTime/Scenes/Campaign/。ManorBuilder 負責配置，ManorJourney 使用 CaveRoom 的固定步長與 CaveWorldMemory 的快照。ManorLift 由 PlayerMotor2D 透過 IPlayerCarrier 承載。閃光使霧消退六秒，畫中線索顯示六秒，鬼魂離開 4.8 秒。解完一組畫廊踏板或取得物品後，在同一房間重試保留進度。

# 2026-12-12 洞穴六房

本節取代下方 12/11 的第三區地圖、進階錄影及閃光取得位置。三個正式場景各含兩段，段內以石像為重生點，換正式場景時清除兩種記憶。選關頁點「洞窟」可連玩，點單房則為練習。

| 場景（Assets/_OneMoreTime/Scenes/Campaign） | 前半 | 後半 |
|---|---|---|
| Area03_Room01.unity | 7.1 微光洞口，蘑菇、水池、連跳井 | 7.2 逆流之晶，按 W 取得進階錄影，倒放暫停登高，錄下黃晶並倒放送回井口 |
| Area03_Room02.unity | 8.1 幽暗石窟，青苔、折返、倒放攀升與落石 | 8.2 消失的階梯，錄製踩板，保存回溯復原易碎平台，分身正放觸發階梯 |
| Area03_Room03.unity | 9.1 螢火迷宮，倒放離板撤牆，錄左路、右路定格、七秒門 | 9.2 地下宅邸，光井、舊櫃、閃光道具與霧中出口 |
| Area04_Room01.unity | 進場已有閃光，移除重複拾取 | 其餘宅邸關卡沿用原設計 |

預設 WASD 配置可在暫停選單改鍵，畫面提示會同步。長按 K 開始，短按 K 保存並回溯，短按 K 播放。保存後先點右 Shift 再按 K 可從尾端倒放，按住右 Shift 暫停分身。站穩地面再跳上分身。7.2 用右跳錄下弧線，分身倒放上升時在星光略下方按住右 Shift。8.1 和 9.2 改往左錄。8.2 和 9.1 首次觸發踏板時鏡頭展示連動機關，展示時暫停模擬。9.1 等分身停在板上後過橋，站穩對岸再點右 Shift。高台定格建議在上升前半段按 J，太高會跳不上去。9.2 按 W 取得閃光，靠近迷霧按 I 顯示出口階梯。

只重建這四個場景可用 Unity 的 Tools > One More Time > Rebuild cave pairs and manor entrance。生成器管理 Five Area Managed 根節點。美術包含 Tools/Cave/polish.py 產生的新增像素圖、AssetPacks/Tileable/20261210 的 Current 切圖及既有洞窟素材，採像素圖層、光暈和螢火，不需要匯入完整素材包。舊 Cave_Room01–07 保留。

# 五區旅程整合 — 2026-12-11

使用者已確認的五區取代本機舊「八房第一章→七房第二章」流程。以 PR #3（234a8a12a02c0da299ed1fc4489459437f3fd740）為整合來源，保留本機洞窟世界回溯、蘑菇運動與閃光裝備支援。

| 區域 | 正式場景 | 引入能力／來源 |
|---|---|---|
| 1 森林 | Main_Room01、02、03 | PR #3 定格教學 |
| 2 瀑布 | Main_Room05、06、08 | PR #3 錄影與回放 |
| 3 洞窟 | Campaign/Area03_Room01、02、03 | 原洞窟 1–5 房重新編排；進階回放 |
| 4 宅邸 | Campaign/Area04_Room01、02、03 | 原洞窟 6 房與 7.1–7.3；閃光 |
| 5 雪地／櫻花林 | 未建立正式場景，選關禁用 | 濾鏡機制示範保留，完整地圖尚未製作 |

## 新六房

- 3-1 回放停格橋：合併洞窟入口的蘑菇、青苔與易碎平台，刪去長串重複跳台。錄影抵達 HOLD 水晶感應台後，按住回放方向鍵維持水晶橋。鬆開會消失，玩家在橋上時不能鬆手。
- 3-2 逆向回聲高塔：保留洞窟落石與高塔攀升。REVERSE 水晶只接受倒播中的錄影，啟動後石門有八秒通行時間；門內有人時不夾人。
- 3-3 螢火逆行石門：原第五房左右分流核心保留，刪減前段彈射。左路倒播感應台開門十秒，真人走右路。原為了單記憶而永久啟動的支架改成普通固定踏階，定格可獨立留在右路。
- 4-1 閃光舊宅：保留原第六房宅邸路線，移除前段蘑菇井；屋內取得閃光，清晰期六秒、冷卻 1.2 秒，過關必須取得。
- 4-2 水晶殘廳：原第七房前、中段，吊燈踩後 1.65 秒墜落，搭配迷霧與安全石像。
- 4-3 宅邸深處：原第七房末段，新增霧中逆向感應台與定格跨高台的收尾。完成僅顯示第四區完成／第五區未開放，不假接最終結局。

## 流程與記憶

GameStructure.RoomScenes 是正式十二房唯一順序。主選單保留開場，開始後依序玩四區；選關頁區域名稱從該區起連玩，個別房間按鈕為獨立練習。Flash 能力練習目前使用 4-1 宅邸教學；濾鏡練習沿用 PR 的 Debug_Ability5，不代表第五區完成。

能力逐區累積，第三區正式開放倒播與按住暫停。直接進第三／四區也配置必要能力；直接練習 4-2／4-3 提供已取得閃光。第四區取得閃光後跨房保留，R／死亡保留；重新開始旅程清除。

每房各一份定格、一份錄影，可同時存在；錄影仍最多十秒、手動開始，沿 PR 長按 0.25 秒開始、短按保存／回放／重播。R 保留兩份記憶，換房清除兩份。舊四教學不套新共存規則。防空中疊高採 PR 的離開捕捉身體與真實落地門檻，角色位移只有 motor 一個負責。

CaveMemoryGate 的水晶橋／逆向門使用真正錄影姿態及方向／暫停狀態；其狀態和原有落石、蘑菇、崩塌、吊燈、霧都由同一 RewindPlaytest 固定時鐘快照。閃光取得、石像啟動屬持久進度。

## 原內容與備份

開工前備份：`/Users/cpcap/Goat-Game-Backups/20261211-five-areas/project-before.tgz`，3950 檔案逐檔 SHA-256 檢查通過。旁附 manifest.json、working.patch 與 git-status.txt，含未提交／未追蹤檔、Git 與既有 Artifacts；排除可重建的 Library／Temp／Logs／obj。

舊 Main_Room04／07 已由 Unity AssetDatabase 移除；第一、二區使用的六房及共用素材保留。原 Cave_Room01–07 保留為改編來源／回歸場景，不列入正式選關與啟用的 Build Settings。不要執行舊八房生成器覆蓋五區配置。

若要復原，先將備份解壓至另一個新資料夾，確認來源完整再決定替換；不要直接解壓覆蓋目前專案，避免舊新檔案混雜。

## 啟動與重建

開啟 `Assets/_OneMoreTime/Scenes/MainMenu.unity` 按 Play；五區選關可進前四區，或直接開 Campaign/Area03_Room01.unity／Area04_Room01.unity 局部試玩。

Unity 選單 `Tools > One More Time > Build Five Area Campaign` 使用真實 Unity API 重建六房並配置正式清單。重建會拒絕 Play 模式及未儲存場景，管理新場景自己的 Five Area Managed 根內容；生成前備份現有場景。命令：

```
unity run "/Users/cpcap/Goat Game" --timeout 180 -- -executeMethod OneMoreTime.EditorTools.CaveRoomBuilder.BuildFiveAreas
```

使用者後續授權先重建 Web 再推送；Web 已重建並完成 Arc 的 3-1／4-1 入口與部分操作抽查。19 場景與交付 ZIP 詳 BUILD.md 最新段落。第五區未開放；未更新 itch.io。測試數字與實際限制以 TEST_REPORT.md 最新段落為準。
