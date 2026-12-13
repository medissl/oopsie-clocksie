from pathlib import Path
import sys, subprocess, re, math, wave, struct, random, json

ROOT = Path(__file__).resolve().parents[2]
sys.path.insert(0, str(ROOT / 'Publishing/Tools/python'))
from PIL import Image, ImageDraw, ImageFont
import imageio_ffmpeg

FFMPEG = imageio_ffmpeg.get_ffmpeg_exe()
MEDIA, RAW = ROOT/'Publishing/Media', ROOT/'Publishing/Raw'
MEDIA.mkdir(exist_ok=True)
NEAREST = Image.Resampling.NEAREST
PAPER, GOLD, INK = '#ffe8ba', '#e0b45c', '#242136'

def run(args):
    result = subprocess.run([FFMPEG, '-hide_banner', '-loglevel', 'error', '-y', *map(str,args)], capture_output=True, text=True)
    if result.returncode:
        raise RuntimeError(result.stderr[-4000:])

def font(size, bold=False):
    return ImageFont.truetype('C:/Windows/Fonts/consolab.ttf' if bold else 'C:/Windows/Fonts/consola.ttf', size)

def frame(source, seconds, target):
    run(['-ss',seconds,'-i',source,'-frames:v','1','-update','1',target])

def contact_sheets():
    timings=[0,4,6,8,9,10,12,14,15,16,18,20,24,26,28,29]
    sheet=Image.new('RGB',(1280,800),INK)
    d=ImageDraw.Draw(sheet)
    for i,t in enumerate(timings):
        p=RAW/f'intro-{t:02}.png';frame(RAW/'intro.mp4',t,p)
        image=Image.open(p).resize((320,180),NEAREST)
        x,y=(i%4)*320,(i//4)*200
        sheet.paste(image,(x,y));d.text((x+8,y+181),f'{t}s',font=font(15),fill=PAPER)
    sheet.save(MEDIA/'intro-contact.png')
    names=['honest','slow-fail','slow-solved','four-nopes','secret-shortcut','time-god']
    sheet=Image.new('RGB',(1280,600),INK);d=ImageDraw.Draw(sheet)
    for i,name in enumerate(names):
        p=RAW/(name+'-still.png');frame(RAW/(name+'.mp4'),1.0,p)
        x,y=(i%2)*640,(i//2)*200
        sheet.paste(Image.open(p).resize((355,200),NEAREST),(x,y))
        d.text((x+365,y+80),name,font=font(17),fill=PAPER)
    sheet.save(MEDIA/'gameplay-contact.png')

def brand():
    native=Image.open(MEDIA/'native-logo.png').convert('RGBA')
    logo=native.crop(native.getbbox())
    god=Image.open(MEDIA/'native-god.png').convert('RGB')
    cover=Image.new('RGB',(630,500),INK)
    cover.paste(god.resize((896,504),NEAREST),(0,0))
    d=ImageDraw.Draw(cover)
    d.rectangle((0,0,240,500),fill='#39344f')
    cover.paste(logo.resize((366,198),NEAREST),(30,38),logo.resize((366,198),NEAREST))
    d.text((32,304),'YOU BROKE A CLOCK.',font=font(18,True),fill=PAPER)
    d.text((32,333),'IT HAD A DAD.',font=font(18,True),fill=PAPER)
    d.rectangle((30,412,603,490),fill=INK)
    d.text((43,424),'TIME HEALS NOTHING.',font=font(27,True),fill=GOLD)
    d.text((44,463),'A LITTLE PIXEL ADVENTURE / PLAY FREE',font=font(14),fill=PAPER)
    d.rectangle((7,7,622,492),outline=GOLD,width=2)
    cover.save(MEDIA/'cover-630x500.png')

    header=Image.new('RGB',(960,280),INK)
    header.paste(god.resize((498,280),NEAREST),(462,0))
    d=ImageDraw.Draw(header);d.rectangle((0,0,459,279),fill='#302b51')
    header.paste(logo.resize((366,198),NEAREST),(34,18),logo.resize((366,198),NEAREST))
    d.rectangle((458,0,463,280),fill=GOLD)
    d.text((36,242),'TIME HEALS NOTHING.',font=font(22,True),fill=GOLD)
    header.save(MEDIA/'header-960x280.png')

    bg=Image.new('RGB',(384,384),'#191724');d=ImageDraw.Draw(bg)
    for x,y,r in [(62,71,35),(289,242,49),(104,323,18)]:
        d.ellipse((x-r,y-r,x+r,y+r),outline='#2a253e',width=2)
        d.line((x,y,x,y-r+9),fill='#302a41',width=2)
        d.line((x,y,x+r-12,y+10),fill='#302a41',width=2)
    bg.save(MEDIA/'page-background.png')

    icon=Image.new('RGBA',(256,256),(0,0,0,0))
    clock=native.crop((25,78,70,132));factor=min(218/clock.width,238/clock.height)
    clock=clock.resize((round(clock.width*factor),round(clock.height*factor)),NEAREST)
    icon.paste(clock,((256-clock.width)//2,(256-clock.height)//2),clock)
    dest=ROOT/'Assets/Release/Brand';dest.mkdir(exist_ok=True)
    icon.save(dest/'app-icon.png')

    end=Image.new('RGB',(1280,720),INK);d=ImageDraw.Draw(end)
    d.rectangle((34,34,1245,685),outline=GOLD,width=3)
    big=logo.resize((732,396),NEAREST)
    end.paste(big,((1280-big.width)//2,66),big)
    d.text((640,507),'TIME HEALS NOTHING.',font=font(34,True),fill=GOLD,anchor='mm')
    d.text((640,575),'PLAY FREE / BROWSER + WINDOWS',font=font(25,True),fill=PAPER,anchor='mm')
    d.text((640,631),'medissl.itch.io/oopsie-clocksie',font=font(23),fill='#bdb4ba',anchor='mm')
    end.save(MEDIA/'trailer-end.png')

def overlay(name, title, subtitle=''):
    im=Image.new('RGBA',(1280,720),(0,0,0,0));d=ImageDraw.Draw(im)
    d.rectangle((0,625,1279,719),fill=(36,33,54,235))
    d.text((640,648),title,font=font(28,True),fill=PAPER,anchor='mm')
    if subtitle:d.text((640,687),subtitle,font=font(20),fill=GOLD,anchor='mm')
    target=RAW/(name+'-overlay.png');im.save(target);return target

def soundtrack(seconds, target):
    rate=48000;rng=random.Random(71);data=bytearray();beat=60/116
    bass=[73.416,87.307,65.406,58.270]
    melody=[293.665,0,349.228,391.995,440,0,391.995,349.228]
    impacts=[8,9.5,13.8,17.6,22.07,26.87,28.47,31.5,32.67,37.57,38.67]
    for i in range(int(seconds*rate)):
        t=i/rate;age=t%beat;n=rng.random()*2-1
        b=bass[int(t/(beat*8))%4]
        drone=(math.sin(t*b*math.tau)+.35*math.sin(t*b*2*math.tau))*.024
        pulse=math.sin(t*b*math.tau)*math.exp(-age*12)*.06 if t>12 else 0
        lead=0
        if t>13.8:
            note=melody[int(t/beat)%len(melody)]
            if note:lead=math.sin(t*note*math.tau)*math.exp(-age*6)*.035
        kick=math.sin(age*(90-90*age)*math.tau)*math.exp(-age*22)*.10 if t>12 else 0
        hat=n*math.exp(-(t%(beat/2))*110)*.012 if t>13.8 else 0
        accent=0
        for at in impacts:
            dt=t-at
            if 0<=dt<.65:accent+=(math.sin(dt*(65-35*dt)*math.tau)*.13+n*.035)*math.exp(-dt*8)
        # Leave room for dialogue; the false shortcut gets an awkward musical pause.
        level=.45 if 9.5<t<13.8 else .25 if 28.6<t<30.8 else 1
        sample=max(-.8,min(.8,(drone+pulse+lead+kick+hat+accent)*level))
        sample*=min(1,t/1.2,max(0,(seconds-t)/1.2))
        left=int(sample*32767);right=int(sample*.96*32767)
        data.extend(struct.pack('<hh',left,right))
    with wave.open(str(target),'wb') as wav:
        wav.setnchannels(2);wav.setsampwidth(2);wav.setframerate(rate);wav.writeframes(data)

def trailer():
    # The launch trailer reveals the premise and honest opening, never later traps or solutions.
    specs=[
        ('intro',0,1.7,None),('intro',3.0,6.8,None),('01-card',0,1.6,None),
        ('intro',14.6,4.3,None),('honest',0,4.6,None),('02-card',0,1.6,None),
        ('honest',.6,2.8,None),('intro',28,1.7,None),('trailer-end',0,3.8,None)
    ]
    parts=[];total=0
    for i,(source,start,duration,caption) in enumerate(specs):
        out=RAW/f'edit-{i:02}.mp4';still=source.endswith('card') or source=='trailer-end'
        args=['-loop',1,'-i',MEDIA/(source+'.png'),'-f','lavfi','-i','anullsrc=r=48000:cl=stereo'] if still else ['-ss',start,'-t',duration,'-i',RAW/(source+'.mp4')]
        if caption:
            args+=['-loop',1,'-i',overlay(str(i),*caption)]
            args+=['-filter_complex','[0:v]scale=1280:720:flags=neighbor,fps=30,setsar=1[v];[v][1:v]overlay=0:0:shortest=1[out]','-map','[out]','-map','0:a']
        else:args+=['-vf',('crop=800:450:120:180,scale=1280:720:flags=neighbor,fps=30,setsar=1' if i==6 else 'scale=1280:720:flags=neighbor,fps=30,setsar=1'),'-map','0:v','-map','1:a' if still else '0:a']
        args+=['-af',f'afade=t=in:d=0.025,afade=t=out:st={duration-.05}:d=0.05','-t',duration,'-c:v','libx264','-preset','fast','-crf',18,'-pix_fmt','yuv420p','-r',30,'-c:a','aac','-b:a','192k','-ar',48000,'-ac',2,'-shortest',out]
        run(args);parts.append(out);total+=duration
    listing=RAW/'edits.txt';listing.write_text(''.join("file '"+p.as_posix()+"'\n" for p in parts))
    assembled=RAW/'assembled.mp4';run(['-f','concat','-safe',0,'-i',listing,'-c','copy',assembled])
    music=RAW/'original-trailer-score.wav';soundtrack(total+1,music)
    run(['-i',assembled,'-i',music,'-filter_complex','[0:a]volume=1.1[a];[1:a]volume=0.72[b];[a][b]amix=inputs=2:duration=first:normalize=0,alimiter=limit=0.95[out]','-map','0:v','-map','[out]','-c:v','copy','-c:a','aac','-b:a','192k','-movflags','+faststart',MEDIA/'oopsie-clocksie-trailer.mp4'])
    manifest=[dict(source=s,start=a,seconds=d,caption=c) for s,a,d,c in specs]
    (MEDIA/'trailer-edit.json').write_text(json.dumps(dict(plannedSeconds=total,segments=manifest),indent=2))
    print(f'Edited trailer: {total:.2f} seconds; real captured footage + original score.')

def screenshots():
    choices=[('honest',1.4,'01-a-perfectly-normal-morning'),('honest',3.6,'02-one-jump-at-a-time'),('intro',6.2,'03-the-morning-routine')]
    for source,t,name in choices:
        frame(RAW/(source+'.mp4'),t,MEDIA/(name+'.png'))
    run(['-ss',.4,'-t',3.8,'-i',RAW/'honest.mp4','-vf','fps=10,scale=640:-1:flags=neighbor,split[a][b];[a]palettegen=max_colors=96[p];[b][p]paletteuse=dither=none','-loop',0,MEDIA/'gameplay-preview.gif'])

if __name__=='__main__':
    if '--trailer' in sys.argv:trailer()
    else:
        brand();screenshots();contact_sheets()
        print('Created cover, header, background, app icon, end card, five screenshots and gameplay preview.')
