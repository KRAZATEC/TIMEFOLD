"""Bundle actual v1.1 route frames into a local, network-free viewer with no dependencies."""
from pathlib import Path
import re,base64
root=Path(__file__).resolve().parents[2]
src=root/'Scratch/Frames110'
out=root/'Builds/1.1.0/TIMEFOLD-Field-Guide.html'
log=(root/'Docs/QA/v110/Route.txt').read_text(encoding='utf8')
begin=int(re.search(r'TF_ORBIT begin frame=(\d+)',log)[1])
end=int(re.search(r'TF_ORBIT PASS degrees=\S+ end=(\d+)',log)[1])
jump=int(re.search(r'TF_ROUTE 01b-Jump .+?frame=(\d+)',log)[1])
earlier=int(re.search(r'TF_ROUTE 02-Earlier .+?frame=(\d+)',log)[1])
later=int(re.search(r'TF_KEY frame=(\d+) Q ',log)[1])-1
assert 58<=end-begin<=62
def img(n):
    raw=(src/f'{n:05d}.jpg').read_bytes()
    assert raw.startswith(b'\xff\xd8') and raw.endswith(b'\xff\xd9')
    return "'data:image/jpeg;base64,"+base64.b64encode(raw).decode('ascii')+"'"
def frames(first,last):return '['+','.join(img(i) for i in range(first,last))+']'
html=(root/'Tools/Build/FieldGuide.html').read_text(encoding='utf8')
html=html.replace('/*ORBIT*/[]',frames(begin,begin+60)).replace('/*JUMP*/[]',frames(jump-4,jump+10))
html=html.replace('/*LATER*/null',img(later)).replace('/*EARLIER*/null',img(earlier))
out.write_text(html,encoding='utf8')
print(out.name,out.stat().st_size,'bytes. 60 orbit frames, 14 jump frames, 2 eras.')
