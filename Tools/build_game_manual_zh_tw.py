from pathlib import Path
from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.ttfonts import TTFont
pdfmetrics.registerFont(TTFont('ManualTC','/System/Library/Fonts/Supplemental/Arial Unicode.ttf'))
pdfmetrics.registerFontFamily('ManualTC',normal='ManualTC',bold='ManualTC',italic='ManualTC',boldItalic='ManualTC')
# Reuse the English edition's layout and vector illustrations, not its output file.
source=Path('Tools/build_game_manual.py').read_text().split("\nstart('A mountain in five parts'")[0]
source=source.replace('Goat_Game_Manual.pdf','Goat_Game_Manual_zh-TW.pdf').replace('Helvetica-Bold','ManualTC').replace('Helvetica','ManualTC')
source=source.replace("spaceAfter=10)","spaceAfter=10,wordWrap='CJK')")
translations={
'Goat Game - Game Manual and Development State':'山羊遊戲：遊戲手冊與開發現況',
'GOAT GAME  /  FIELD MANUAL':'山羊遊戲 ／ 遊戲手冊',
'Development edition  |  09 December 2026':'開發版手冊 ｜ 2026 年 12 月 9 日',
'Memories in motion':'記憶能力圖解',
'Schematic examples - diagrams explain the actions, not exact level layouts':'以下為操作示意圖，並非實際關卡配置。',
'Shutter / leave a position':'快門 ／ 留下一個位置',
'1  Capture':'1  拍下定格','2  Move away':'2  移動離開','3  Copy stays':'3  殘影留在原地',
'Tap Shutter':'短按快門鍵','Keeps a plate held':'持續壓住壓力板',
'The cyan copy stays at the captured position while the live goat continues. A new shutter replaces only this copy.':'青色殘影留在拍攝位置，玩家可繼續行動。再次使用快門只會替換這個定格殘影。',
'Record & Replay / leave an action':'錄製與回放 ／ 留下一段行動',
'1  Record':'1  錄製','2  Fast rewind':'2  快速倒帶','3  Replay':'3  回放',
'Hold Record: 0.25 s':'長按錄製鍵 0.25 秒','Tap to finish':'短按結束錄製','Tap to play the route':'短按回放路線',
'The world rewinds to the recording start. Participating objects wait there until replay begins. The recorded goat then follows the saved route while you move independently.':'世界倒帶至開始錄製的狀態，受影響物件暫停等待回放。回放開始後，錄製的山羊沿保存路線行動，玩家則可自由移動。',
'Record & Replay+ / control the timeline':'進階錄製與回放 ／ 控制時間軸',
'START':'起點','END':'終點','Tap direction: reverse at the cursor':'短按方向鍵：從目前時間點反向播放','Hold direction: pause replay':'按住方向鍵：暫停回放',
'One place, two eras':'同一地點，兩個時代',
'Area 5 - the landscape changes with time':'第五區：隨時代改變的景觀',
'The present is a tundra covered in everlasting snow and hail. Through the Filter, the same place becomes its warm past: a sakura forest in bloom.':'現在的第五區是被永恆積雪與冰雹籠罩的凍原。透過濾鏡，同一片土地會呈現過去的模樣：溫暖、櫻花盛開的森林。',
'PRESENT / TUNDRA':'現在 ／ 凍原','PAST / SAKURA FOREST':'過去 ／ 櫻花森林','Tap Filter':'短按濾鏡鍵',
'Switch back and forth between these landscapes. The cold present and warm past are two eras of Area 5, not separate destinations. The lens transition makes the change feel like viewing the world through a different camera filter.':'使用濾鏡在兩種景觀間來回切換。寒冷的現在與溫暖的過去，是第五區的兩個時代，而非不同地點。鏡頭轉場讓切換如同透過不同相機濾鏡觀看世界。',
'Use the changed landscape':'運用改變後的地景',
'Era-specific terrain can offer different routes. Switch to the era that provides the surface you need, then combine that route with your earlier abilities. Exact paths and puzzles will be defined with the three Area 5 room layouts.':'不同時代的地形可提供不同路線。切換到具有所需落腳處的時代，再搭配先前獲得的能力前進。確切路線與謎題將隨第五區的三個房間配置一同設計。',
'Concept illustration only. Area 5 rooms and their snow, hail and sakura artwork are still to be developed; the current Filter lab demonstrates era switching with practice bridge surfaces.':'本頁為概念示意。第五區房間及雪、冰雹、櫻花美術仍待製作；目前的濾鏡測試場使用練習橋面示範時代切換。'
}
# Replace literal values safely, preserving the drawing code.
import ast
class Translate(ast.NodeTransformer):
 def visit_Constant(self,node):
  if isinstance(node.value,str) and node.value in translations:node.value=translations[node.value]
  return node
exec(compile(ast.fix_missing_locations(Translate().visit(ast.parse(source))),'<manual layout>','exec'))

start('五個區域的登山旅程','遊戲架構、能力操作、測試場與開發現況')
p('旅程橫跨五種環境。每區包含三個房間，並引入一種相機能力。先前取得的能力會保留，讓後續謎題能結合記憶與地形，創造更多解法。')
table([['區域／環境','新能力','房間／狀態'],['1 森林','快門（Shutter）','1–3：已有內容'],['2 瀑布','錄製與回放','4–6：已有內容'],['3 洞窟','進階錄製與回放','7–9：規劃中'],['4 宅邸','閃光燈（Photoflash）','10–12：規劃中'],['5 凍原／櫻花森林','濾鏡（Filter）','13–15：規劃中']],[177,166,168])
h('目前可玩的六個房間')
p('森林沿用原有第 1、2、3 房。瀑布依序保留原有第 <b>5、6、8</b> 房，在新架構中顯示為全遊戲第 4、5、6 房。場景檔名保留舊編號，以維持資產參照。')
p('原有河道機關第 4 房與雙瀑布第 7 房仍保存在專案內，但已移出目前主線與新版 Debug 選單。其餘九個房間等待新的配置。')
p('新遊戲仍由原本的開場劇情開始。本手冊會區分已實作內容與未來規劃。',small)
end()
start('操作與快門','第一區：森林')
table([['動作','預設配置 1','預設配置 2'],['移動','WASD','方向鍵'],['跳躍／向下穿過平台','空白鍵／S + 空白鍵','空白鍵／↓ + 空白鍵'],['快門','J','Z'],['錄製／回放','K','X'],['回放方向／按住暫停','右 Shift','左 Shift'],['濾鏡','L','C'],['重試／暫停','R／Esc','R／Esc']],[205,153,153])
p('可從主選單的按鍵設定，或暫停選單的選項，切換配置及自訂按鍵。若使用自訂配置，請以動作名稱對照目前按鍵。',small)
h('留下一個定格殘影')
p('<b>1.</b> 選擇適合的位置，例如壓力板上，或能利用殘影輔助前進的地方。<br/><b>2.</b> 短按快門鍵。快門聲與畫面開合會短暫暫停遊戲，並在當下位置留下相同姿勢的殘影，不會重設關卡。<br/><b>3.</b> 繼續行動，利用殘影作為落腳處，或讓它持續壓住壓力板。<br/><b>4.</b> 再按一次快門，即可用新殘影替換舊殘影。')
p('一個快門殘影可與一份已保存的回放同時存在。替換快門殘影不會刪除錄影、重設回放時間，或中斷錄製物件的回放。錄製中與快速倒帶期間無法使用快門。')
end()
start('錄製、倒帶與回放','第二區：瀑布')
h('先留下行動，再與記憶合作')
p('<b>1. 準備。</b> 選好錄製起點，規劃移動路線、壓板等待，或與可移動物件的互動。<br/><b>2. 長按錄製鍵 0.25 秒。</b> 山羊上方的圓環會填滿；電影膠卷與暖色效果表示錄製已開始。<br/><b>3. 執行動作。</b> 最多錄製 10 秒，包含移動與停留等待。<br/><b>4. 短按錄製鍵結束。</b> 達到時間上限也會自動結束。畫面中的世界快速倒帶至開始錄製時的狀態，而不是重新載入關卡。<br/><b>5. 再短按一次開始回放。</b> 與錄製的山羊同步行動，利用它的路線解開謎題。')
h('錄製後留下的內容')
p('淡淡的暖色軌跡顯示保存的路線。回放殘影同樣使用暖色，畫面底部有進度條及目前時間標記。回放結束後，殘影會停在最後一幀並保留。播放途中短按錄製鍵，可從頭重播；再次長按則錄製新內容，覆蓋舊錄影。')
p('被設定為受回溯影響的箱子、漂浮物及移動平台會一起倒帶。快速倒帶結束後，這些物件會保持靜止，直到回放開始。具有錄製回放資料的箱子與浮木會依保存的動作移動。哪些物件受影響由開發設定決定，不會在遊戲中顯示標籤。')
h('測試場練習')
p('先在練習壓力板上留下快門殘影，再錄製穿越閘門的路線，回放時走自己的路。也可在錄製時推動箱子，觀察其倒帶與回放。此時仍可使用先前取得的快門能力。')
end()
start('進階回放與濾鏡','第三區：洞窟；第五區：凍原／櫻花森林')
h('進階錄製與回放（Record & Replay+）')
p('錄製、快速倒帶、軌跡與端點保留方式皆與基礎回放相同。升級後可控制保存錄影的播放方向。')
p('<b>短按回放方向鍵</b>：從目前時間點反向播放；再短按一次切回正向。<br/><b>按住回放方向鍵</b>：暫停回放，玩家仍可移動；放開後以原方向繼續播放。<br/>到達任一端點時，殘影會停留。短按方向鍵可沿路返回；已錄製的箱子與浮木也跟隨相同播放方向。')
p('練習錄下在壓力板上等待的動作，再利用反向或暫停回放調整時機，同時讓玩家走另一條路。快門與基礎錄製功能仍然保留。')
h('濾鏡：看見過去')
p('短按濾鏡鍵，在現在與過去之間切換。鏡片由畫面左上方旋入並放大，過去視角帶有淡淡的懷舊效果。不同時代的地形會改變可碰撞狀態；若切換會使山羊卡進新出現的地形，該次切換不會執行。')
p('在測試場比較現在與過去的橋面，切換時代取得不同落腳處，再搭配快門與進階回放。第五區的現在是永恆積雪與冰雹籠罩的凍原，過去則是溫暖的櫻花森林。濾鏡將切換這兩種景觀。目前測試場仍使用練習橋面；正式地景美術與房間配置尚待製作。')
h('閃光燈（Photoflash）')
y-=65
p('本版的閃光燈測試欄位尚未開放。濾鏡測試場包含先前已實作的能力；閃光燈完成後再加入。',small)
end()
illustrated_memories()
illustrated_filter()
start('Debug 模式使用方式','能力測試、主線選關與資產展示')
h('1／能力測試場')
table([['欄位','可用能力'],['快門','快門'],['錄製與回放','快門＋基礎回放'],['進階錄製與回放','快門＋進階回放'],['閃光燈','尚未開放，保留欄位'],['濾鏡','快門＋進階回放＋濾鏡；閃光燈待加入']],[173,338])
p('四個已開放的測試場共用練習配置，包含地板、箱子、壓力板、閘門、移動平台及高處落腳平台。濾鏡測試場另有現在與過去的橋面。按 Esc 開啟暫停選單，再選擇返回主選單。')
h('2／主線房間')
p('依新順序選擇六個已實作房間。洞窟、宅邸與凍原／櫻花森林的九個未來欄位會顯示，但無法選取。主線測試依照正式流程開放能力，不會直接給予後期能力。')
h('3／資產自由展示空間')
p('視覺資產排列於有標籤的展示列，並設有可行走地板。進入時預設為飛行，使用目前設定的方向鍵四向移動。按 <b>Tab</b> 切換一般行走／跳躍與飛行；按 <b>F1</b> 開啟可搜尋的專案資產清單；按 <b>Esc</b> 返回選單。')
p('展示涵蓋匯入的精靈圖及未切片圖片，包括角色影格、地形、場景裝飾、水體、背景、道具與介面美術。動畫影格分別展示，方便檢視。非視覺專案檔案則列於資產清單。',small)
end()
start('目前遊戲狀態','已實作內容、保留資料與後續開發')
h('可遊玩內容')
p('目前有<b>六個啟用中的主線房間</b>，分布於森林與瀑布，包含平台跳躍、存檔雕像、壓力板、移動平台、漂浮箱子、水域危險、橋樑路線、升降梯／步行轉場，以及大瀑布後的洞窟出口。開場劇情保持完整。其餘九房仍在規劃，尚未完成。')
h('能力與視覺系統')
p('快門、基礎錄製／回放、進階回放及濾鏡已有實作，並各自提供累積前期能力的測試場。閃光燈仍為預留功能。專案可能保留較早的手電筒原型，但不將其當成新規劃的閃光燈能力。')
p('已有山羊動畫、溺水與雕像復活、石像啟動、像素能力圖示、組合相機裝備、動畫水體與瀑布、草地／泥土變體、木橋與支架、洞窟裝飾、出口標誌，以及可循環的森林背景。')
h('選單與保留內容')
p('暫停選單提供繼續、重設、按鍵選項及返回主選單。主線死亡次數顯示於暫停畫面，開始新遊戲時歸零。舊教學、EchoFoothills、舊測試場及移出主線的房間仍保留在專案中；新版 Debug 只顯示本手冊所述的三大分類。')
h('目前開發範圍')
p('這是開發中的版本，並非已完成的十五房遊戲。後續工作包含九個後期房間、閃光燈、凍原與櫻花地景美術、縮短路線後的出入口調整，以及完整流程平衡。現有場景識別名稱保持不變。')
p('場景生成與 PDF 排版檢查，不等同遊戲驗證。本次架構調整尚未完成全程鍵盤試玩、謎題平衡或可發布版本驗證；遊戲試玩仍由開發者進行。',small)
end();c.save();print(OUT)
