from reportlab.pdfgen import canvas
from reportlab.lib.colors import HexColor
from reportlab.platypus import Paragraph,Table,TableStyle
from reportlab.lib.styles import ParagraphStyle
from reportlab.lib.enums import TA_LEFT
from pathlib import Path
OUT=Path('output/pdf/Goat_Game_Manual.pdf'); OUT.parent.mkdir(parents=True,exist_ok=True)
c=canvas.Canvas(str(OUT),pagesize=(595,842));c.setTitle('Goat Game - Game Manual and Development State');c.setAuthor('Goat Game project')
ink=HexColor('#203b36');gold=HexColor('#ac7138');cream=HexColor('#f7f4ec');muted=HexColor('#53665e')
body=ParagraphStyle('body',fontName='Helvetica',fontSize=11,leading=16,textColor=ink,spaceAfter=10)
small=ParagraphStyle('small',parent=body,fontSize=9,leading=13)
y=0;page=0

def start(title,sub):
 global y,page
 page+=1;c.setFillColor(cream);c.rect(0,0,595,842,fill=1,stroke=0);c.setFillColor(ink);c.rect(0,742,595,100,fill=1,stroke=0)
 c.setFillColor(HexColor('#e4c795'));c.setFont('Helvetica-Bold',10);c.drawString(42,810,'GOAT GAME  /  FIELD MANUAL')
 c.setFillColor(cream);c.setFont('Helvetica-Bold',24);c.drawString(42,773,title)
 c.setFont('Helvetica',10);c.drawString(42,754,sub);y=715

def p(text,style=body):
 global y
 a=Paragraph(text,style);w,h=a.wrap(511,800);a.drawOn(c,42,y-h);y-=h+12

def h(text):
 global y
 y-=7;c.setFillColor(gold);c.setFont('Helvetica-Bold',15);c.drawString(42,y,text);y-=24

def table(rows,widths):
 global y
 t=Table([[Paragraph(str(x),small) for x in r] for r in rows],colWidths=widths)
 t.setStyle(TableStyle([('BACKGROUND',(0,0),(-1,0),HexColor('#e0e6d8')),('VALIGN',(0,0),(-1,-1),'TOP'),('TOPPADDING',(0,0),(-1,-1),9),('BOTTOMPADDING',(0,0),(-1,-1),9),('LINEBELOW',(0,0),(-1,-1),.4,HexColor('#c5ccbf'))]))
 w,hh=t.wrap(511,750);t.drawOn(c,42,y-hh);y-=hh+17

def end():
 assert y>55,(page,y)
 c.setStrokeColor(HexColor('#c5ccbf'));c.line(42,44,553,44);c.setFillColor(muted);c.setFont('Helvetica',9);c.drawString(42,28,'Development edition  |  09 December 2026');c.drawRightString(553,28,str(page));c.showPage()

start('A mountain in five parts','Structure, abilities, playtests and current development status')
p('Climb through five environments. Each part contains three rooms and introduces one camera ability. Abilities carry forward, giving later puzzles more ways to combine memories and the world.')
table([['Part / setting','New ability','Rooms / status'],['1 - Forest','Shutter','1-3: existing'],['2 - Waterfall','Record & Replay','4-6: existing'],['3 - Cavern','Record & Replay+','7-9: planned'],['4 - Mansion','Photoflash','10-12: planned'],['5 - Tundra / Sakura Forest','Filter','13-15: planned']],[177,166,168])
h('The six-room playable sequence')
p('Forest uses the existing Rooms 1, 2 and 3. Waterfall keeps the former Rooms <b>5, 6 and 8</b>, in that order. These now appear as global Rooms 4, 5 and 6. Scene filenames keep their original numbers to preserve references.')
p('The former riverworks Room 4 and twin-waterfall Room 7 are retained as archived content. They are not part of the active route or the reorganized Debug menu. The remaining nine rooms await new layouts.')
p('The opening cinematic remains the beginning of a new journey. This edition describes implemented behavior separately from future content.',small)
end()
start('Controls and Shutter','Part 1 - Forest')
table([['Action','Preset 1','Preset 2'],['Move','WASD','Arrow keys'],['Jump / drop through','Space / S + Space','Space / Down + Space'],['Shutter','J','Z'],['Record / replay','K','X'],['Replay direction / hold','Right Shift','Left Shift'],['Filter','L','C'],['Retry / pause','R / Esc','R / Esc']],[205,153,153])
p('Change presets or individual bindings through Key Bindings in the main menu or Options in the pause menu. The manual uses action names when a custom binding may differ.',small)
h('Leave a frozen copy')
p('<b>1.</b> Find a useful position, such as a pressure plate or a place from which a frozen copy will help your route.<br/><b>2.</b> Tap Shutter. A camera click briefly pauses the action and leaves a copy at your exact pose. The room does not reset.<br/><b>3.</b> Continue moving and use the copy as a stepping surface or to keep a pressure plate pressed.<br/><b>4.</b> Tap Shutter again to replace that copy with a new one.')
p('One shutter copy and one saved replay can coexist. Replacing the shutter copy preserves the recording, replay position and recorded object playback. Shutter is unavailable during recording and the fast rewind.')
end()
start('Record, rewind, replay','Part 2 - Waterfall')
h('Record an action, then cooperate with it')
p('<b>1. Prepare.</b> Choose where the recording should begin. Plan a route, a wait on a plate, or an interaction with a movable object.<br/><b>2. Hold Record for 0.25 seconds.</b> The circle above the goat fills. Film strips and a warm filter show that recording has begun.<br/><b>3. Perform the action.</b> Movement and waiting are recorded for up to 10 seconds.<br/><b>4. Tap Record to finish.</b> At the time limit it finishes automatically. The visible world rapidly rewinds to the recording start; it does not reload the level.<br/><b>5. Tap Record again to replay.</b> Move alongside the saved goat and use its route to solve the puzzle.')
h('What stays in the world')
p('A subtle warm trace shows the saved route. The replay uses a warm afterimage and a bottom progress bar with a current-time marker. It stops at the final frame and remains there. Tap Record during playback to restart from the beginning. Hold Record again to replace the saved recording.')
p('Participating crates, floating objects and moving platforms rewind with the recording. After the fast rewind, participating objects stay frozen until replay starts. Crates and logs with recorded playback follow their saved movement. Object participation is configured per object; it is not a gameplay label.')
h('Try this in the lab')
p('Leave a shutter copy on the practice plate, record a route past the gate, then replay it while taking your own route. Push a crate while recording to observe its rewind and replay. The earlier Shutter ability remains available.')
end()
start('Advanced replay and Filter','Parts 3 and 5 - Cavern, then Tundra / Sakura Forest')
h('Record & Replay+')
p('Recording, fast rewind, traces and persistent endpoints work like basic replay. The upgrade adds control over the direction of the saved playback.')
p('<b>Tap the direction key</b> to reverse playback at its current timestamp. Tap again to switch back to forward playback.<br/><b>Hold the direction key</b> to pause the replay while you move. Release a hold to resume in the same direction.<br/>A replay reaching either end stays there. A direction tap can send it back along the route. Recorded crates and logs follow the same playback direction.')
p('Practice recording a wait on the plate, then reverse or hold playback to arrange the timing while your live goat takes a different route. Shutter and basic recording remain available.')
h('Filter - see the past')
p('Tap Filter to switch between present and past. A lens rotates in from the top-left corner and expands into view; the past uses a subtle nostalgic treatment. Terrain assigned to each era changes solidity. A switch is rejected if newly solid terrain would trap the goat.')
p('In the Filter lab, compare the Present bridge and Past bridge, switch to reach the alternate surface, and combine the route with shutter and advanced replay. The final background artwork for the past remains undecided. The lab uses the existing environment with the lens treatment.')
h('Photoflash')
# Deliberately leave the requested ability section blank.
y-=65
p('The Photoflash playtest slot is unavailable in this edition. The Filter lab contains all earlier implemented abilities; Photoflash will join it when implemented.',small)
end()
start('Using Debug Mode','Three destinations for development and viewing')
h('1 / Ability playtests')
table([['Slot','Available abilities'],['Shutter','Shutter'],['Record & Replay','Shutter + basic replay'],['Record & Replay+','Shutter + upgraded replay'],['Photoflash','Unavailable (reserved slot)'],['Filter','Shutter + upgraded replay + Filter; Photoflash reserved']],[173,338])
p('The four available practice rooms share a safe practice layout with a floor, crates, a pressure plate, gate, moving platform and upper perch. Filter adds present/past bridge surfaces. Esc opens pause; return to the main menu from there.')
h('2 / Main levels')
p('Select any of the six implemented rooms in their new order. The nine future Cavern, Mansion and Tundra / Sakura Forest slots are visible but disabled. Main-level debug entries follow campaign ability availability rather than granting later abilities.')
h('3 / Asset free space')
p('Visual assets are arranged in labeled exhibition rows with walkable floors. Start in flight and move in four directions using your current movement bindings. Press <b>Tab</b> to switch to ordinary walking and jumping, or back to flight. Press <b>F1</b> for the searchable project asset inventory. Press <b>Esc</b> to return to the menu.')
p('The exhibit catalog covers imported sprites and unsliced image textures, including character frames, terrain, scenery, water, backgrounds, props and interface artwork. Frames are displayed individually for inspection. Project files that are not visual assets are listed in the generated inventory.',small)
end()
start('Current game state','Implemented content, retained work and what comes next')
h('Playable content')
p('<b>Six active main rooms</b> span Forest and Waterfall. They include platforming, checkpoint statues, pressure plates, moving platforms, floating crates, water hazards, bridge routes, lift/walk transitions and the grand waterfall cave exit. Introductory storytelling remains intact. The other nine rooms are planned, not completed.')
h('Ability and presentation systems')
p('Shutter, basic recording/replay, advanced playback and Filter have implementations and dedicated cumulative practice entries. The requested Photoflash feature remains reserved. Older flashlight prototype files may exist, but they are not presented as the new Photoflash ability.')
p('Available presentation includes goat animation, drowning and statue revival, stone checkpoint activation, pixel ability icons, assembled camera equipment, animated water and waterfall assets, grass/dirt variants, wooden bridges and supports, cave scenery, exit signs and looping forest backgrounds.')
h('Menus and retained content')
p('The pause menu supports resume, reset, keybinding options and returning to the menu. Main-game deaths are tracked on pause and reset with New Game. Legacy tutorials, EchoFoothills, older practice scenes and removed main-route rooms remain in the project for preservation; the new Debug menu exposes only its three requested sections.')
h('Development boundaries')
p('This is a development build, not a completed 15-room game. Future work includes all nine later-part rooms, Photoflash, the final past background, entrance/exit polish for the shortened route and full-route balancing. Existing scene identifiers remain stable.')
p('Scene generation and PDF layout review are separate from gameplay validation. Full keyboard traversal, puzzle balancing and a distributable build have not been certified for this restructuring. Playtesting remains with the developer.',small)
end();c.save();print(OUT)
