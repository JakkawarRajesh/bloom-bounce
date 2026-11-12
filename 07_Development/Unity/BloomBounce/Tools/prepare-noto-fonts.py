"""Bundle static Noto Sans faces from a pinned Google Fonts source, with its license."""
from pathlib import Path
import hashlib, json, sys, urllib.request
sys.path.insert(0, str(Path(__file__).resolve().parents[1] / 'Logs' / 'FontTools'))
from fontTools.ttLib import TTFont
from fontTools.varLib.instancer import instantiateVariableFont

project = Path(__file__).resolve().parents[1]
cache = project / 'Logs' / 'TypographySource'
output = project / 'Assets' / 'Resources' / 'Fonts'
cache.mkdir(parents=True, exist_ok=True)
output.mkdir(parents=True, exist_ok=True)
def fetch(url):
    request = urllib.request.Request(url, headers={'User-Agent': 'BloomBounce-font-preparation'})
    with urllib.request.urlopen(request, timeout=45) as response:
        return response.read()
record = cache / 'noto-source.json'
revision = '8b0a1d0f5983c89bc2b93f1b5fb55f9e252744b5'
base = 'https://raw.githubusercontent.com/google/fonts/' + revision + '/ofl/notosans/'
source = cache / 'NotoSans-variable.ttf'
source.write_bytes(fetch(base + 'NotoSans%5Bwdth,wght%5D.ttf'))
(output / 'NotoSans-OFL.txt').write_bytes(fetch(base + 'OFL.txt'))
assets = {}
for style, weight in [('Regular', 400), ('Bold', 700)]:
    font = TTFont(source)
    font = instantiateVariableFont(font, {'wght': weight, 'wdth': 100}, inplace=True, updateFontNames=True)
    destination = output / ('NotoSans-' + style + '.ttf')
    font.save(destination)
    assets[destination.name] = hashlib.sha256(destination.read_bytes()).hexdigest()
    cmap = font.getBestCmap()
    print(style, 'symbols:', {f'U+{code:04X}': code in cmap for code in [0x2190,0x2191,0x2192,0x2193,0x2713,0xd7,0xb7,0x2013,0x2019]})
data = {'revision': revision, 'source': base + 'NotoSans%5Bwdth,wght%5D.ttf',
        'sourceSha256': hashlib.sha256(source.read_bytes()).hexdigest(), 'assets': assets}
record.write_text(json.dumps(data, indent=2) + '\n', encoding='utf-8')
print(json.dumps(data, indent=2))
