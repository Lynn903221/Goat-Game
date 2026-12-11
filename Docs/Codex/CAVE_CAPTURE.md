# 第二大關定格／錄影的拍攝效果

2026-11-22，沿用原森林主線的0.32秒上下快門、黑色／透明度與合成相機聲參數，第二大關五房共用。錄影外觀參考RewindPlaytestHUD的42 UI單位膠片邊、180 UI單位／秒齒孔移動與0.16秒滑入，但沒有把debug的長按Q、倒帶或Shift規則帶入洞窟。

- E成功保存定格：快門與聲音；清除定格沒有新快門。
- Q開始錄影：快門與聲音，錄影期間持續膠片、淡暖色／顆粒和REC秒數。
- Q成功保存（包含死前錄影保存）：快門與聲音，移除錄影邊框與REC。
- 與既有記憶互斥而拒絕的按鍵、過短錄影未保存、播放和清除不會當成新拍攝。
- 暫停凍結效果時鐘；R／重生清掉舊動畫。換房釋放Texture和合成AudioClip；音量使用GameAudio.EffectsVolume。

此處是拍攝呈現，沒有插入第一大關的0.32秒模擬停頓。所有既有E/Q操作與記憶保存時點仍由CaveRoom.Step管理，相機動畫不阻擋按鍵、不暫停玩家／落石／石門／錄影。因此不會讓第五房原六秒解法被新增動畫改掉時序。

程式：Assets/_OneMoreTime/Runtime/Cave/CaveCapturePresentation.cs；CaveRoom.cs初始化、Tick、成功動作觸發、OnGUI與OnDestroy接入。森林主線移除後，快門時長已獨立保存在CaveCapturePresentation.SnapDuration，不依賴原ShutterAbility。RewindPlaytestHUD.cs維持原樣。GUI.matrix在全畫面快門後還原，暫停／死亡視窗能正常顯示；頂欄改不透明避免殘留REC字樣。

使用Unity plugin的using-unity、unity-cli、unity-pipeline、create-ui及其imgui-skill.md／ui-visual-design.md，沿用既有IMGUI。顆粒採[Unity 6000.6 GUI.DrawTextureWithTexCoords](https://docs.unity.com/en-us/engine/6000.6/script-reference/unityengine/gui/drawtexturewithtexcoords)的alpha blending，只覆蓋遊戲區，操作列保持可讀。

驗證：真實Unity 6000.6.0f1編譯，CaveRoomTests 14/14，原生ScreenCapture抽查定格快門／開始快門／錄影邊框與REC／保存快門；證據Artifacts/QA/CaveCapture-20261121/。最後降低顆粒和暖色強度屬純顯示，重新編譯與擷取畫面，未重跑玩法suite。沒有宣稱人工聲音聽感、完整鍵盤全章或Web驗收。

重現：開Cave_Select按Play，選任一房；E定格後E清除，Q開始、等待、Q保存。Tools/Cave/CaveCaptureChecks.cs以相同動作固定動畫時刻供畫面抽查，會留AutoTick=false，檢查後退出Play。Editor交接為Cave_Select Edit Mode。
