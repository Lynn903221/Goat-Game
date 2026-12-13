"""Rebuild original cave pixel layers & sound bank. Run from project root with Pillow and numpy."""
from pathlib import Path
import math, random, wave
from PIL import Image, ImageDraw
import numpy as np

root = Path('Assets/_OneMoreTime')
art = root / 'Art/Cave/SixRooms'
rng = random.Random(1712)
r = rng.randint

def canvas(w,h):
    global im,d
    im = Image.new('RGBA',(w,h))
    d = ImageDraw.Draw(im)

def save(name):
    im.save(art / (name+'.png'))

def box(x,y,w,h,col):
    if w<1 or h<1: return
    d.rectangle((x,y,x+w-1,y+h-1),col)

# Distant flooded gallery, two layers with staggered angular columns
for layer in range(2):
    canvas(768,256)
    if not layer:
        for y in range(256):
            k = math.exp(-((y-154)/60)**2)
            box(0,y,768,1,(9+int(15*k),15+int(63*k),36+int(62*k)))
    for i in range(42 if not layer else 15):
        x = r(0,767)
        y = rng.choice([0,256])
        sign = 1 if not y else -1
        length = r(25,178 if not layer else 116)
        a,b = (('#101f37','#122942') if not layer else ('#0a1227','#0e1c30'))
        w = r(13,56)
        for j in range(0,length,4):
            width = int(w*(1-j/length)**.68)+r(0,3)
            box(x-width,y+j*sign,width*2,5,a)
            box(x+width//3,y+j*sign,width//2,5,b)
        for k in range(5):
            box(x+r(-w,w),y if sign==1 else 256-length//2,2,length//2,b)
    if not layer:
        for i in range(360):
            box(r(0,767),r(30,228),r(1,2),1,rng.choice(['#296075','#347d86']))
    save(['Gallery','Spires'][layer])

for variant in range(3):
    canvas(96,128)
    for y in range(0,128,7):
        inset = int((y/128)**2*(7 if not variant else 40))
        x = inset+r(0,4)
        while x<92-inset:
            w = min(r(10,32),96-inset-x)
            a = r(0,3)
            c = ['#0c1224','#10172c','#161d35','#1b233d','#242e48','#30405b','#39516b']
            k = max(0,4-y//17)+r(0,1)
            d.polygon([(x,y+1),(x+w-3,y-2),(x+w,y+5),(x+w-4,y+11),(x+1,y+10)],c[k])
            d.line((x,y+1,x+w-3,y-2),c[k+1])
            box(x+1,y+4,w//3,2,c[max(0,k-1)])
            x += w
    if variant:
        for i in range(12):
            x = r(0,94)
            h = r(2,48)
            box(x,0,1,h,'#245466')
            for y in range(1,h,4):
                box(x-r(0,2),y,3,2,rng.choice(['#35867c','#1c5b65']))
    save('Basalt'+str(variant))

canvas(80,80)
for i in range(22):
    x = r(0,79)
    for y in range(r(1,35)):
        box(x-y,y,1,1,(255,244,193,32))
save('Rays')
canvas(32,20)
for x,h in [(5,9),(15,17),(25,6)]:
    box(x-1,20-h,3,h,'#2c6777')
    box(x,20-h,1,h,'#6db5a1')
    d.ellipse((x-5,19-h,x+5,25-h),'#14909a')
    box(x-5,24-h,11,2,'#85fbe1')
    box(x-2,20-h,3,1,'#c4ffea')
save('Mycelium')
canvas(32,32)
for i in [7,14,22,30]:
    d.line([(i,0),(int(i*.8),int(i*.4)),(int(i*.51),int(i*.51)),(int(i*.4),int(i*.8)),(0,i)],'#b9aab080')
for i in [0,.35,.7,1]:
    d.line((0,0,31,31*i),'#b9aab080')
    d.line((0,0,31*i,31),'#b9aab080')
save('WebCorner')
canvas(48,40)
for x in [0,9,17,32]:
    d.line([(x,0),(x+6,9),(x+1,16),(x+13,22),(x+14,38)],'#130f22',2)
    d.line([(x+1,16),(x-4,19),(x-6,28)],'#28182b')
save('Fissure')
canvas(40,64)
box(0,0,40,64,'#4e2f36')
box(3,3,34,59,'#201824')
for y in [15,30,45,60]:
    box(1,y,38,3,'#8f5740')
    box(1,y,38,1,'#c38451')
    for x in range(4,34,4):
        h=r(6,11)
        box(x,y-h,3,h,rng.choice(['#7d4042','#655046','#49615b','#3e3b50']))
        box(x,y-3,3,1,'#b78654')
save('Library')
canvas(24,24)
box(1,1,22,22,'#673c32')
for x in range(3,21,5):
    box(x,2,3,20,'#995b3c')
d.rectangle((1,1,22,22),outline='#cb8d53',width=2)
d.line((2,2,21,21),'#df985a',3)
save('PackingCase')
canvas(32,22)
box(1,3,30,19,'#552534')
box(3,1,26,19,'#ae5532')
for y in [2,9,19]:
    box(1,y,30,2,'#ffc568')
for x in [4,25]:
    box(x,1,3,20,'#e49337')
box(13,8,7,7,'#ffdc87')
box(15,10,3,4,'#5d3443')
save('CameraTrunk')
canvas(10,24)
box(3,11,4,12,'#f4ce90')
box(1,22,8,2,'#a96039')
d.polygon([(4,0),(8,7),(5,10),(1,8)],'#ff8b28')
box(4,5,2,5,'#fff7ae')
save('Taper')
canvas(32,16)
d.polygon([(2,2),(16,9),(29,2),(29,6),(16,14),(2,6)],'white')
save('Chevron')
canvas(48,12)
d.ellipse((0,0,47,11),outline='white',width=2)
save('Halo')

bank = root/'Audio/Cavern'
bank.mkdir(parents=True,exist_ok=True)
rate=22050
noise=np.random.default_rng(52)
def clip(name,a):
    samples=np.asarray(np.clip(a,-1,1)*32767,dtype='<i2')
    with wave.open(str(bank/(name+'.wav')),'wb') as output:
        output.setparams((1,2,rate,len(samples),'NONE','NONE'))
        output.writeframes(samples.tobytes())
def times(sec):
    return np.arange(round(sec*rate))/rate
def tone(t,f):
    return np.sin(2*np.pi*t*f)
def strike(t,f):
    return (tone(t,f)+.28*tone(t,f*2.01)+.13*tone(t,f*3.9))*np.exp(-3*t)*np.minimum(1,t*80)
t=times(24)
music=np.zeros_like(t)
for i,f in enumerate([147,110,131,98]):
    u=times(8)
    chord=sum(tone(u,f*k) for k in [1,1.5,2.005,3])
    music[(np.arange(len(u))+i*6*rate)%len(t)]+=.042*chord*np.sin(np.pi*u/8)**2
for i,f in enumerate([587,880,784,440,523,659,440,0,392,587,784,659,392,294,440,0]):
    u=times(3)
    music[(np.arange(len(u))+round(i*1.5*rate))%len(t)]+=.21*strike(u,f)
clip('Grotto',music)
u=times(1)
for name,signal in {
    'Drop':strike(u,790+250*u)*np.exp(-11*u),
    'Record':strike(u,440)+.6*np.roll(strike(u,660),1600),
    'Reverse':tone(u,920-630*u)*np.exp(-6*u)*np.sin(96*u),
    'Shutter':noise.normal(size=len(u))*(np.exp(-100*u)+.5*np.roll(np.exp(-145*u),1900)),
    'Gate':tone(u,68+30*u)*np.sin(49*u)*np.exp(-3*u)+.23*np.roll(strike(u,590),7200),
    'Spark':strike(u,988)+np.roll(strike(u,1480),2400),
    'Failure':tone(u,305-210*u)*np.exp(-5*u),
    'Spring':tone(u,242+950*u)*np.exp(-12*u),
    'Beacon':strike(u,392)+np.roll(strike(u,587),3400)+np.roll(strike(u,784),6900)
}.items():
    clip(name,.46*signal*np.minimum(1,(1-u)*30))
