"""Cut a private 720p trailer from the QA player's genuine frames. Requires numpy and FFmpeg with drawtext."""
from pathlib import Path
from math import pi
import os, subprocess, re, wave, shutil
import numpy as np
root=Path(__file__).resolve().parents[2]
work=root/'Scratch'
frames=work/'Frames110'
out=root/'Builds/1.1.0/TIMEFOLD-Trailer.mp4'
exe=shutil.which('ffmpeg') or next((work/'TrailerTool/imageio_ffmpeg/binaries').glob('ffmpeg*.exe'))
log=(work/'Film110.log').read_text(encoding='utf8')
total=int(re.search(r'TF_ROUTE PASS movie=(\d+)',log).group(1))
marks={k:int(v) for k,v in re.findall(r'TF_ROUTE (\d+\w?)-\S+ [^\n]*?frame=(\d+)',log)}
fps=15
# 100 bpm, nine frames per beat. Cuts are tied to solution-independent landmarks.
edl=[
 ('00',-4,36,'opening'),
 ('01',-3,18,'Archive Lobby'),
 ('01b',-64,81,'orbit and jump'),
 ('02',-31,36,'time shift'),
 ('03',-41,36,'shutter'),
 ('04',-4,36,'gallery'),
 ('05',-14,54,'service span'),
 ('06',-5,36,'irrigation'),
 ('07',-19,63,'roots'),
 ('08',-31,36,'core'),
 ('10',-43,54,'stabilization'),
 ('11b',-39,54,'coast'),
 ('11b',-45,63,'end card')]
labels=[]
indices=[]
for mark,offset,count,caption in edl:
    start=max(0,marks[mark]+offset)
    labels.append((len(indices),count,caption))
    indices.extend(range(start,start+count))
assert max(indices)<total
duration=len(indices)/fps
# Original score. Pair a soft struck bell with an offset delay, swell pads and a filtered sea bed.
sr=48000
rng=np.random.default_rng(201)
samples=int(duration*sr)
bus=np.zeros((samples,2),dtype=np.float64)
def add(at,a,pan=0):
    i=int(at*sr)
    n=min(len(a),samples-i)
    if n>0:bus[i:i+n]+=a[:n,None]*np.sqrt([.5-.4*pan,.5+.4*pan])
def seconds(s):return np.arange(int(sr*s))/sr
def pitch(note):return 440*2**((note-69)/12)
def pluck(at,note,amp,pan):
    t=seconds(2.6)
    x=2*pi*t*pitch(note)
    s=amp*(1-np.exp(-t*145))*(np.sin(x+.2*np.sin(x*2.01)*np.exp(-9*t))+.3*np.sin(x*2.01)*np.exp(-6*t)+.095*np.sin(x*4.02)*np.exp(-2*t))*np.exp(-t*2.55)
    add(at,s,pan)
    add(at+.45,.28*s,-pan)
    add(at+.90,.12*s,pan)
chords=[[45,52,59,60,64],[41,48,55,60,64],[48,55,59,64,67],[43,50,57,59,62],
        [45,52,60,64,71],[41,48,57,60,67],[38,45,53,57,64],[43,50,59,62,69]]
for bar in range(int(duration/2.4)+1):
    at=bar*2.4
    ch=chords[bar%len(chords)]
    for j,n in enumerate(ch):
        t=seconds(3.6)
        a=2*pi*pitch(n)*t
        e=(1-np.exp(-5*t))*np.minimum(1,(3.6-t)*.84)**2
        add(at,.069*e*(np.sin(a)+.54*np.sin(a*1.0039+.3*np.sin(t*5))),(-1)**j*.67)
    for j,k in enumerate([2,4,3,1,4,3,2,3]):
        if bar<2 and j%2:continue
        pluck(at+.3*j,ch[k]+(12 if j%4==0 else 0),.115 if j%2 else .175,(-1)**j*.69)
    if 1<bar<13:
        for beat in [0,1.5,2.5,3]:
            t=seconds(.59)
            add(at+beat*.6,.27*np.exp(-7*t)*np.sin(2*pi*(pitch(ch[0]-12)*t+2.1*(1-np.exp(-49*t)))))
        for beat in [1,3]:
            t=seconds(.22)
            add(at+beat*.6,.042*rng.normal(size=t.size)*np.exp(-t*24),.24)
for pos,length,caption in labels:
    if caption in ['time shift','roots','stabilization','end card']:
        t=seconds(1.8)
        motion=np.sin(np.pi*t/1.8)**3
        wavelet=np.sin(2*pi*(136*t+41*t*t))
        add(pos/fps-.44,.12*motion*(wavelet+.15*rng.normal(size=t.size)),.25)
        pluck(pos/fps+.5,81,.2,-.44)
t=np.arange(samples)/sr
bus*=np.minimum(np.minimum(1,t*4),(duration-t)*.56)[:,None]
bus=np.tanh(bus*1.2)
bus*=.85/np.max(abs(bus))
track=work/'TidalSignal.wav'
with wave.open(str(track),'wb') as dst:
    dst.setparams((2,2,sr,0,'NONE','not compressed'))
    dst.writeframes(np.round(bus*32767).astype('<i2').tobytes())
filters=[]
def box(x,y,w,h,c,i,n):
    filters.append(f"drawbox=x={x}:y={y}:w={w}:h={h}:color={c}:t=fill:enable='between(n,{i},{i+n-1})'")
def title(txt,x,y,size,color,i,n):
    filters.append(f"drawtext=fontfile=LiberationSans.ttf:text='{txt}':x={x}:y={y}:fontsize={size}:fontcolor={color}:enable='between(n,{i},{i+n-1})'")
mint='0x78ffdf'; bone='0xfff6da'; gold='0xffbe65'
for i,n,label in labels:
    if label in ['opening','end card']:
        box(0,0,1280,720,'0x04141f@0.87',i,n)
        box(455,218,370,2,mint,i,n)
        box(613,215,54,8,gold,i,n)
        title('A S T E R     /     R E S E A R C H    S T A T I O N','(w-tw)/2',248,20,mint,i,n)
        if label=='opening':
            title('One station. Two eras.','(w-tw)/2',309,79,bone,i,n)
            title('T W E N T Y     Y E A R S     A P A R T','(w-tw)/2',438,23,gold,i,n)
        else:
            title('TIME','625-tw',297,111,bone,i,n)
            title('FOLD',632,297,111,mint,i,n)
            title('V 1 . 1      /      W I N D O W S     +     A N D R O I D','(w-tw)/2',448,21,gold,i,n)
    else:
        # Preserve the player's objectives and controls throughout the gameplay clips.
        filters.append(f'fade=t=in:s={i}:n=3')
        filters.append(f'fade=t=out:s={i+n-3}:n=3')
# Per-shot fades use enable to avoid changing subsequent cuts.
filters=[f+":enable='between(n,"+str(int(f.split(':s=')[1].split(':')[0]))+","+str(int(f.split(':s=')[1].split(':')[0])+2)+")'" if f.startswith('fade=') else f for f in filters]
filters+=['fade=in:s=0:n=7',f'fade=out:s={len(indices)-14}:n=14','format=yuv420p']
cmd=[str(exe),'-hide_banner','-loglevel','error','-y','-threads','2','-framerate',str(fps),'-f','image2pipe','-vcodec','mjpeg','-i','-','-i',str(track),
     '-filter_threads','2','-vf',','.join(filters),'-c:v','libx264','-threads','3','-preset','veryfast','-crf','17','-c:a','aac','-b:a','192k','-movflags','+faststart','-shortest',str(out)]
with subprocess.Popen(cmd,cwd=root/'Game/Assets/TextMesh Pro/Fonts',stdin=subprocess.PIPE) as p:
    for idx in indices:p.stdin.write((frames/f'{idx:05d}.jpg').read_bytes())
    p.stdin.close()
    if p.wait():raise SystemExit('Encoding failed')
subprocess.run([str(exe),'-v','error','-xerror','-i',str(out),'-map','0:v:0','-map','0:a:0','-f','null','-'],check=True)
print(f'{len(indices)} gameplay and title frames, {duration:.1f} seconds, original stereo score, complete A/V decode passed')
