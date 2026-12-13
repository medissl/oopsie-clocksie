"""Launch cut: captured play, no puzzle solutions or ending spoilers."""
import math, random, struct, wave, json
from make_media import *

def card(name, lines, small=''):
    im=Image.new('RGB',(1280,720),INK); d=ImageDraw.Draw(im)
    d.rectangle((32,32,1247,687),outline=GOLD,width=3)
    face=ImageFont.truetype('C:/Windows/Fonts/impact.ttf',100)
    for i,line in enumerate(lines):
        d.text((640,272+i*118),line,font=face,fill=PAPER if i==0 else GOLD,anchor='mm',stroke_width=2,stroke_fill='#11101c')
    if small:d.text((640,570),small,font=font(24,True),fill='#bdb4ba',anchor='mm')
    im.save(RAW/(name+'.png'))

def score(seconds, path):
    rate=48000; rng=random.Random(442); data=bytearray(); beat=60/144
    notes=[146.83,174.61,196,220,196,174.61,130.81,0]
    for i in range(round(seconds*rate)):
        t=i/rate; age=t%beat; noise=rng.uniform(-1,1)
        # A mock movie opening becomes a brisk arcade track, then pauses for the soul.
        active=6.2<t<21.8 or 27.4<t<31.3
        bass=[73.42,65.41,87.31,58.27][int(t/(beat*4))%4]
        v=.025*math.sin(math.tau*bass*t)
        if active:
            v+=.1*math.sin(math.tau*(72*age-75*age*age))*math.exp(-age*24)
            v+=noise*.035*math.exp(-(t%(beat/2))*95)
            snare=(t+beat)% (beat*2)
            v+=noise*.055*math.exp(-snare*24)
            note=notes[int(t/(beat/2))%8]
            if note:v+=(1 if math.sin(math.tau*note*t)>0 else -1)*.025*math.exp(-(t%(beat/2))*9)
            v+=.035*math.sin(math.tau*bass*t)*math.exp(-age*8)
        for at in [0.7,2.2,5.3,11.8,15.8,17.1,18.4,19.7,27.4,31.3]:
            a=t-at
            if 0<=a<.5:v+=(.13*math.sin(math.tau*(70*a-45*a*a))+noise*.035)*math.exp(-a*9)
        if 22<t<27.4:v*=.22
        v*=min(1,t/.1,max(0,(seconds-t)/.8))
        sample=round(max(-.85,min(.85,v))*32767)
        data.extend(struct.pack('<hh',sample,round(sample*.97)))
    with wave.open(str(path),'wb') as w:
        w.setnchannels(2);w.setsampwidth(2);w.setframerate(rate);w.writeframes(data)

def make():
    card('accident',['ONE SMALL ACCIDENT.'], 'A perfectly normal morning. Allegedly.')
    card('grudge',['ONE HUGE GRUDGE.'])
    card('simple',['JUST GET TO THE END.'], 'How hard could it be?')
    brand()
    # source, in, duration, crop; tight crops make actual character action readable.
    specs=[('intro',0,.7,None),('intro',8.3,.9,None),('intro',28.4,.6,None),
      ('accident',0,1.3,None),('intro',14.7,1.8,None),('grudge',0,.9,None),
      ('honest',0,4,None),('coin-pop',0,1.3,(850,478,70,160)),('simple',0,1.3,None),
      ('time-god',.3,2.7,None),('slow-fail',0,1.3,(800,450,150,220)),
      ('freeze-fail',0,.8,(800,450,140,240)),('rush-fail',0,1.2,(800,450,140,200)),
      ('clock-delivery',.15,1.6,(800,450,100,200)),
      ('soul-return',.1,5.4,None),('four-nopes',0,1,None),
      ('literal-duck',.1,1.5,None),('intro',28.4,.6,None),('trailer-end',0,3.8,None)]
    parts=[]; total=0
    for i,(name,start,duration,crop) in enumerate(specs):
        still=name in ['accident','grudge','simple','trailer-end']
        path=(MEDIA if name=='trailer-end' else RAW)/(name+('.png' if still else '.mp4'))
        args=['-loop',1,'-i',path,'-f','lavfi','-i','anullsrc=r=48000:cl=stereo'] if still else ['-ss',start,'-i',path]
        vf=('setpts=1.5*PTS,' if name=='soul-return' else '')+(f'crop={crop[0]}:{crop[1]}:{crop[2]}:{crop[3]},' if crop else '')+'scale=1280:720:flags=neighbor,fps=30,setsar=1'
        if name=='trailer-end':vf+=f',fade=t=in:d=0.18,fade=t=out:st={duration-.4}:d=0.4'
        out=RAW/f'launch-{i:02}.mp4'
        run([*args,'-vf',vf,'-map','0:v','-map','1:a' if still else '0:a',
          '-af',('atempo=0.666667,' if name=='soul-return' else '')+f'afade=t=in:d=0.015,afade=t=out:st={duration-.03}:d=0.03',
          '-t',duration,'-c:v','libx264','-preset','fast','-crf',17,'-pix_fmt','yuv420p',
          '-c:a','aac','-b:a','192k','-ar',48000,'-ac',2,out])
        parts.append(out);total+=duration
    listing=RAW/'launch-edits.txt';listing.write_text(''.join("file '"+p.as_posix()+"'\n" for p in parts))
    joined=RAW/'launch-assembled.mp4';run(['-f','concat','-safe',0,'-i',listing,'-c','copy',joined])
    music=RAW/'launch-score.wav';score(total+1,music)
    run(['-i',joined,'-i',music,'-filter_complex','[0:a]volume=1.05[a];[1:a]volume=.8[b];[a][b]amix=inputs=2:duration=first:normalize=0,alimiter=limit=.95[out]',
      '-map','0:v','-map','[out]','-c:v','copy','-c:a','aac','-b:a','192k','-movflags','+faststart',MEDIA/'oopsie-clocksie-trailer.mp4'])
    (MEDIA/'trailer-edit.json').write_text(json.dumps({'seconds':total,'segments':specs,'footage':'Real Unity gameplay, chapters 1, 2, 3 and 5. No ending or solved traps.'},indent=2))
    sheet=Image.new('RGB',(1280,880),INK);d=ImageDraw.Draw(sheet)
    for i,t in enumerate([.8,2.7,4.3,6.4,9,11.3,13.7,16,17.7,19.1,20.7,23.5,26,28.4,30,32]):
        p=RAW/f'launch-review-{i}.png';frame(MEDIA/'oopsie-clocksie-trailer.mp4',t,p)
        x,y=i%4*320,i//4*220;sheet.paste(Image.open(p).resize((320,180),NEAREST),(x,y));d.text((x+8,y+186),f'{t}s',font=font(18),fill=PAPER)
    sheet.save(RAW/'launch-review.png')
    print(f'Launch trailer complete: {total:.1f}s')

if __name__=='__main__':make()
