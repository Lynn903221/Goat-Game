from pathlib import Path
from PIL import Image
import json
b=Path('/Users/Lynn/Documents/ChatGPT/遊戲');p=b/'Goat-Game-level2-preview';root=p/'Assets/Area02ArtPreview/WaterRevision';png=root/'PNG';png.mkdir(parents=True,exist_ok=True);im=Image.open(b/'area02-water-revision-work/Sources/WaterVariantsAtlas.png').convert('RGBA');pal=[(35,102,119),(39,109,125),(43,115,130),(46,120,134),(49,126,139),(54,132,144)];base=pal[3];out=[]
def close(rgb,ps):return min(ps,key=lambda c:sum((rgb[i]-c[i])**2 for i in range(3)))
for n in range(8):
 cell=im.crop(((n%4)*362,(n//4)*362,(n%4+1)*362,(n//4+1)*362)).resize((32,32),Image.Resampling.NEAREST);a=Image.new('RGBA',(32,32));
 for y in range(32):
  for x in range(32):a.putpixel((x,y),(*((base if x<2 or x>29 or y<2 or y>29 else close(cell.getpixel((x,y))[:3],pal))),255))
 name=f'RiverBodyVariant{n}';a.save(png/(name+'.png'));out.append({'name':name,'path':str((png/(name+'.png')).relative_to(p)),'kind':'body','variant':n})
spal=pal+[(77,159,170),(110,186,192),(159,219,217)]
for n in range(4):
 c=im.crop((n*362,724,(n+1)*362,1086)).resize((32,32),Image.Resampling.NEAREST);cap=c.crop((0,20,32,32)).resize((32,8),Image.Resampling.NEAREST)
 for phase in range(4):
  a=Image.new('RGBA',(32,32))
  for y in range(8):
   for x in range(32):
    q=cap.getpixel(((x+phase)%32,y));alpha=255 if q[3]>120 else 0;color=close(q[:3],spal) if alpha else (0,0,0)
    if y>=4:alpha=255;color=pal[3] if y>=6 else color
    a.putpixel((x,24+y),(*color,alpha))
  for x in [0,1,30,31]:
   for y in range(24,32):a.putpixel((x,y),(*((159,219,217) if y==26 else base),255 if y>=26 else 0))
  name=f'RiverSurfaceVariant{n}Frame{phase}';a.save(png/(name+'.png'));out.append({'name':name,'path':str((png/(name+'.png')).relative_to(p)),'kind':'surface','variant':n,'frame':phase,'fps':2})
(root/'source-map.json').write_text(json.dumps({'source':'WaterVariantsAtlas.png built-in image generation; nearest-neighbor canonical32px, limited palette, exact common seam bands','ppu':32,'entries':out},ensure_ascii=False,indent=2));print('Generated8body +16surface frames')
