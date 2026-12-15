"""Generate a GitHub preview from the same player capture as the interactive guide."""
from pathlib import Path
import re, shutil, subprocess

root = Path(__file__).resolve().parents[2]
work = root / "Scratch"
exe = shutil.which("ffmpeg") or next((work / "TrailerTool/imageio_ffmpeg/binaries").glob("ffmpeg*.exe"))
log = (root / "Docs/QA/v110/Route.txt").read_text(encoding="utf8")
start = int(re.search(r"TF_ORBIT begin frame=(\d+)", log)[1])
jump = int(re.search(r"TF_ROUTE 01b-Jump .+?frame=(\d+)", log)[1])
preview = root / "Docs/Media/orbit.gif"
filters = (f"trim=end_frame={jump+13-start},fps=10,scale=720:-2:flags=lanczos,split[p][q];"
           "[p]palettegen=max_colors=144:stats_mode=diff[pal];"
           "[q][pal]paletteuse=dither=bayer:bayer_scale=3")
subprocess.run([str(exe), "-hide_banner", "-loglevel", "error", "-y", "-filter_complex_threads", "2",
                "-threads", "2", "-framerate", "15", "-start_number", str(start), "-i",
                str(work / "Frames110/%05d.jpg"), "-filter_complex", filters, "-loop", "0", str(preview)], check=True)
print(preview.name, preview.stat().st_size, "bytes")
