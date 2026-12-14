"""Import only Unity's bundled TMP Essential Resources into a fresh template."""
from pathlib import Path
import tarfile
game=Path(__file__).resolve().parents[2]/'Game'
package=next((game/'Library/PackageCache').glob('com.unity.ugui@*/Package Resources/TMP Essential Resources.unitypackage'))
with tarfile.open(package) as tf:
    for m in tf.getmembers():
        if not m.name.endswith('/pathname'): continue
        p=tf.extractfile(m).read().decode('utf-8-sig').strip()
        dst=(game/p).resolve()
        if not dst.is_relative_to((game/'Assets/TextMesh Pro').resolve()): continue
        for leaf,out in [('asset',dst),('asset.meta',Path(str(dst)+'.meta'))]:
            key=m.name.rsplit('/',1)[0]+'/'+leaf
            if key not in tf.getnames() or out.exists():continue
            out.parent.mkdir(parents=True,exist_ok=True)
            out.write_bytes(tf.extractfile(key).read())
print('TMP:',len(list((game/'Assets/TextMesh Pro').rglob('*.asset'))))
