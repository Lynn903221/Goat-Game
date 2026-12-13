from pathlib import Path
from PIL import Image
import json,shutil
p=Path('Goat-Game-level2-preview');root=p/'Assets/Area03ArtPreview/CoarseRockRevision';png=root/'PNG';png.mkdir(parents=True,exist_ok=True);hist=root/'ReviewOnly_PreviousTexture';hist.mkdir(exist_ok=True)
atlas=Image.open('area03-coarse-rock-work/Sources/CoarseCaveAtlas.png').convert('RGB');palette=[(27,35,54),(34,43,64),(41,51,72),(53,65,90),(65,77,100)];base=palette[2]
for v in range(6):
 x=v%3;y=v//3;im=atlas.crop((x*512+4,y*512+4,(x+1)*512-4,(y+1)*512-4)).resize((16,16),Image.Resampling.NEAREST);colors=[min(palette,key=lambda c:sum((c[k]-pixel[k])**2 for k in range(3))) for pixel in im.getdata()];im.putdata(colors);im=im.resize((64,64),Image.Resampling.NEAREST).convert('RGBA')
 for j in range(64):
  for i in range(64):
   if min(i,j,63-i,63-j)<2:im.putpixel((i,j),base+(255,))
 im.save(png/f'RockMass{v}.png')
 for thin in [False,True]:
  cap=Image.new('RGBA',(64,32))
  for j in range(32):
   for i in range(64):
    if thin and j>=12:continue
    c=im.getpixel((i,j+16));c=palette[4]+(255,) if j<3 else palette[3]+(255,) if j<6 else c;cap.putpixel((i,j),c)
  cap.save(png/f'RockCap{"Thin" if thin else "Full"}{v}.png')
for n in range(1,4):
 target=hist/f'Room0{n}_JoinedStrata.png'
 if not target.exists():shutil.copy2(p/f'Assets/Area03ArtPreview/RockRevision/PNG/Room0{n}_JoinedStrata.png',target)
# Keep exact original alpha; replace fine horizontal carving on ceiling rock with the new coarse rock family.
old=Image.open(p/'Assets/_OneMoreTime/Art/Cave/SixRooms/Basalt2.png').convert('RGBA')
for v in range(6):
 rock=Image.open(png/f'RockMass{v}.png');new=Image.new('RGBA',old.size)
 for y in range(old.height):
  for x in range(old.width):new.putpixel((x,y),rock.getpixel((x%64,y%64))[:3]+(old.getpixel((x,y))[3],))
 new.save(png/f'RockRoof{v}.png')
(root/'source-map.json').write_text(json.dumps({'raw_source':'CoarseCaveAtlas.png generated using approved first/second-area and old-cave references','PPU':32,'mass_world_size':[2,2],'canonical':'nearest 16-cluster pattern expanded into64 physicalpx; 5 flat colors; common2px XY seam strips','roof':'existing Basalt2 alpha byte-identical, RGB simplified; transform/PPU preserved','caps':'2u X1u canvas, thin .375u visible; full1u; common rim','variants':6},indent=2))
print('prepared',len(list(png.glob('*.png'))),'formal PNG and 3 historical textures')
