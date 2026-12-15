"""Mux captured gameplay JPEGs unchanged into a 15 fps Motion JPEG AVI."""
from pathlib import Path
from struct import pack
import re
root=Path(__file__).resolve().parents[2]
base=root/'Scratch/Frames100'
log=(root/'Scratch/Film100.log').read_text(encoding='utf8')
count=int(re.search('TF_ROUTE PASS movie=(\\d+)',log).group(1))
files=[base/f'{n:05d}.jpg' for n in range(count)]
sizes=[p.stat().st_size for p in files]
width,height,rate=1280,720,15
peak=max(sizes)
def chunk(fourcc,body):
    return fourcc+pack('<I',len(body))+body+b'\0'*(len(body)%2)
def group(name,body):
    return chunk(b'LIST',name+body)
avih=chunk(b'avih',pack('<14I',1000000//rate,peak*rate,0,16,count,0,1,peak,width,height,0,0,0,0))
strh=chunk(b'strh',pack('<4s4sIHH8I4h',b'vids',b'MJPG',0,0,0,0,1,rate,0,count,peak,0xffffffff,0,0,0,width,height))
strf=chunk(b'strf',pack('<IiiHH4sIiiII',40,width,height,1,24,b'MJPG',width*height*3,0,0,0,0))
header=group(b'hdrl',avih+group(b'strl',strh+strf))
out=root/'Builds/1.0.0/TIMEFOLD-Walkthrough.avi'
with out.open('wb') as f:
    f.write(b'RIFF\0\0\0\0AVI '+header)
    f.write(b'LIST'+pack('<I',4+sum(8+s+s%2 for s in sizes)))
    offset=f.tell()
    f.write(b'movi')
    idx=[]
    for file,size in zip(files,sizes):
        data=file.read_bytes()
        if not data.startswith(b'\xff\xd8'): raise ValueError(file)
        idx.append(pack('<4sIII',b'00dc',16,f.tell()-offset,size))
        f.write(chunk(b'00dc',data))
    f.write(chunk(b'idx1',b''.join(idx)))
    length=f.tell()
    f.seek(4)
    f.write(pack('<I',length-8))
print(count, 'frames', count/rate,'seconds',length,'bytes')
