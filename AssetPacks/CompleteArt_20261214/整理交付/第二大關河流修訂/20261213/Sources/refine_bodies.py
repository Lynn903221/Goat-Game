from PIL import Image,ImageFilter
from pathlib import Path
b=Path('/Users/Lynn/Documents/ChatGPT/遊戲');im=Image.open(b/'area02-water-revision-work/Sources/WaterVariantsAtlas.png').convert('RGBA');out=b/'Goat-Game-level2-preview/Assets/Area02ArtPreview/WaterRevision/PNG';base=(39,109,125)
for n in range(8):
 c=im.crop(((n%4)*362,(n//4)*362,(n%4+1)*362,(n//4+1)*362)).resize((32,32),Image.Resampling.NEAREST).convert('L');smooth=c.filter(ImageFilter.GaussianBlur(3));a=Image.new('RGBA',(32,32),(*base,255))
 for y in range(2,30):
  for x in range(2,30):
   d=c.getpixel((x,y))-smooth.getpixel((x,y));color=(47,119,135) if d>=4 else (43,114,130) if d>=1.5 else base;a.putpixel((x,y),(*color,255))
 a.save(out/f'RiverBodyVariant{n}.png')
print('Flat common base, sparse generated ripple shapes, no tile frames')
