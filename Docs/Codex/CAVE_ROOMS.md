# 第二大關：螢晶洞窟五房

2026-11-21。五個房間已組成第二大關，依序 1 → 2 → 3 → 4 → 5，自動轉場並保留總時間／死亡次數。每房的記憶和重生點獨立，換房清除記憶；仍保留五個單關練習入口。保留回聲山麓與舊四小關；舊森林主線已於2026-11-22移除。

## 啟動

- 主選單 → 第二大關 · 螢晶洞窟，直接從第一房開始連續探索。
- 主選單 → 玩法測試 / Debug Mode → 09 螢晶洞窟，進入選關／開始第二大關。
- 第一大關回聲山麓完成畫面也提供前往第二大關。
- 或直接開 `Assets/_OneMoreTime/Scenes/Cave/Cave_Select.unity` 按 Play，再選「開始第二大關」或單關。
- 個別場景：同目錄的 `Cave_Room01.unity`、`Cave_Room02.unity`、`Cave_Room03.unity`、`Cave_Room04.unity`、`Cave_Room05.unity`；不依賴先跑選單。
- A/D 或方向鍵移動、Space 跳躍、↓+Space 穿過單向平台、E 定格／清除、Q 開始錄影／保存／播放／清除、R 保留記憶重試、Esc 暫停。

## 草圖對照與配置

| 關卡 | 使用的設計圖 | 落地內容 |
|---|---|---|
| Room 1 | `S__3710986_0.jpg` 的 1.1、`S__3710987_0.jpg` 的 1.2 | 入口階梯、垂直彈射、石像、安全落點、水坑、定格登台、交錯蘑菇攀升 |
| Room 2 | `S__3710988_0.jpg` 的 2.1、`S__3710989_0.jpg` 的 2.2 | 更暗的螢光洞窟、蘑菇折返攀升、青苔、尖刺、易碎／水晶平台、多段重生點 |
| Room 3 | `S__3710990_0.jpg` | 地面／天花板危險、易碎平台、向上及向下的彈射、折返路線、分身引落石、最後低角度尖刺通道 |
| Room 4 | 第四關新草圖 | 蘑菇高塔、定格共鳴支架、錄影攀爬與搭乘跳高、上層青苔／易碎平台、側面尖刺下降段 |
| Room 5 | 第五關 5.1 / 5.2 新草圖 | 洞窟綜合路線、左右分流、左側錄影踏板、右側定格支架、六秒石門、暖色出口燈光 |

白色箭頭與紅色錯誤箭頭是設計路線資料，沒有直接做成遊戲中的路線線條。黃色星光保留為定格提示；蘑菇上的小水晶符文提示彈射方向。依現有角色跳躍與碰撞尺度重整了距離，沒有將未定比例的草圖座標直接當成世界單位。

Room 1 / 2 的兩張圖各自合為一關的前後段；五個 Room 可連續遊玩，也可獨立測試。第四／五關的解謎流程與設計取捨見 [CHAPTER_TWO.md](CHAPTER_TWO.md)。初玩難度／節奏仍需同學實際試玩。

## 機關規則與可調參數

- `CaveMushroom.launchVelocity`：每株自己的彈射向量，依下一落點與現有重力設定。一般蘑菇只由上方落下／踩上觸發，避免從側下方提前彈射。懸掛蘑菇可向下彈射。方向控制可在空中微調；放開 Space 不削弱蘑菇彈力。
- `CaveMoss.acceleration=9`、`braking=5`：只改踩在青苔時的加減速，不改正常地面數值；仍可反向煞停或跳離。
- `CaveCrumble.breakDelay=0.72` 秒：只有活角色站上開始倒數。預設 `regrowDelay=0`，消失後直到死亡／R／保存記憶回到石像才重置。可在 Inspector 設正數，改為一段時間後、玩家離開平台範圍才再生。
- `CaveHazard.warningDelay=0.42` 秒、`triggerDistance=2.2`：玩家或啟用中的分身靠近下方後，鐘乳石延遲墜落。Ready／已播完的錄影不觸發。第三房三處垂直／折返前的指定落石 triggerDistance=6.5，可在安全平台引落等待；蓄勢會閃紅。落石由同一個 Step 更新；暫停不掉落。
- Room 3 最後兩排尖刺固定不落下；低角度蘑菇的垂直速度為 8，保留上方淨空。
- 尖刺、水、落石與出界都回最後啟動的石像。保存的記憶保留；錄影中死亡才顯示 Q 保存死前軌跡／R 捨棄。
- E/Q 共用一份記憶，手動錄影，最多最近 10 秒，完整保留等待與世界座標；保存後回石像，播放一次後消散。這五房不使用 Debug_Rewind 的 Shift 反向與永久殘影規則。

## 檔案與重建

- 五房流程、單一記憶下的支架取捨與最新驗證：[CHAPTER_TWO.md](CHAPTER_TWO.md)。
- Runtime：`Assets/_OneMoreTime/Runtime/Cave/`。
- 生成器：`Assets/_OneMoreTime/Editor/Cave/CaveRoomBuilder.cs`、`CaveArtBuilder.cs`。
- 可重用 Prefab：`Assets/_OneMoreTime/Prefabs/Cave/`：螢光蘑菇、水晶平台、青苔、易碎水晶、固定尖刺、落下鐘乳石。
- 新像素圖：`Assets/_OneMoreTime/Art/Cave/`。十張 32×32 原創程序繪製素材，無外部素材下載；Point、Full Rect、無 mipmap。沿用專案山羊動畫、石像和流水動畫素材。
- 測試：`Assets/_OneMoreTime/Tests/PlayMode/CaveRoomTests.cs`。
- Tools → One More Time → Build Designer Cave Rooms 可重建；只管理 `Designer Cave Managed` / `Cave Selection Managed` 根物件與本功能專用資產。有未儲存的洞窟場景會拒絕重建；已有場景先備份到 `Artifacts/SceneBackups/`。
- WebBuilder 已把六個 Cave 場景加入其明確清單；本次沒有重新輸出既有 Web 成品。

已讀並採用 Unity plugin 的 `using-unity`、`unity-cli`、`unity-pipeline`、`create-2d-physics` 與 `legacy-2d-physics.md`；Pipeline 的 `commands/scenes.md`、`commands/scripts.md`、`commands/capture.md`、`commands/editor-lifecycle-and-observability.md`、`commands/build-and-compilation.md`。沿用現有 Rigidbody2D／Physics2D kinematic motor；核對 Unity 6000.6 的 [BoxCast](https://docs.unity.com/en-us/engine/6000.6/script-reference/unityengine/physics2d/boxcast) 與 [BoxCollider2D](https://docs.unity.com/en-us/engine/6000.6/script-reference/unityengine/boxcollider2d) 文件。

最新完整五房順暢度檢查與修正：[CHAPTER_TWO_FLOW_REVIEW.md](CHAPTER_TWO_FLOW_REVIEW.md)。
