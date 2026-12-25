# Google Play one cikan gorsel (1024x500), Ucte Uc 2.0: 3B carsi (tools/art3/uu_one_cikan.py cizer) + logo + asili tabelada alt baslik. python3 one_cikan.py <cikti> [diller]
import sys, os, numpy as np
from PIL import Image, ImageFilter
K = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, K); import uu_magaza20 as U
ART = K + '/../../UcteUc/Assets/UcteUc/Resources/Art/'; W, H = 2048, 1000
TAG = dict(tr='ÜÇLÜ KARO EŞLEŞTİRME', en='TILE MATCH PUZZLE', de='KACHEL-PUZZLE', es='UNE TRES FICHAS', fr='PUZZLE DE TUILES', it='PUZZLE DI TESSERE', pt='COMBINE TRÊS PEÇAS', az='ÜÇLÜ DAŞ UYĞUNLAŞDIRMA')
kirp = lambda i: i.crop(i.getchannel('A').point(lambda v: 255 if v > 16 else 0).getbbox())
def golge(can, im, x, y, r, dy, k, ink=(30, 14, 6)):
    a = Image.new('L', can.size, 0); a.paste(im.getchannel('A'), (x, y + dy)); s = Image.new('RGBA', can.size, ink + (0,)); s.putalpha(a.filter(ImageFilter.GaussianBlur(r)).point(lambda v: int(v * k))); can.alpha_composite(s); can.alpha_composite(im, (x, y))
def ciz(dil):
    z = Image.open(K + '/one_cikan_zemin.jpg').convert('RGB').resize((W, H), Image.LANCZOS); b = z.filter(ImageFilter.GaussianBlur(17)); m = Image.fromarray(np.tile((np.clip((1200 - np.arange(W)) / 420, 0, 1) * 255).astype(np.uint8), (H, 1))); z = Image.composite(b, z, m)
    y_ = Image.new('RGB', (W, H), (255, 246, 226)); z = Image.composite(Image.blend(z, y_, .16), z, m).convert('RGBA'); cx = 575
    lo = kirp(Image.open(ART + f'logo_{"tr" if dil in ("tr", "az") else "en"}.png').convert('RGBA')); k = min(900 / lo.width, 690 / lo.height); lo = lo.resize((round(lo.width * k), round(lo.height * k)), Image.LANCZOS)
    q = 1.35; g = Image.open(U.T + 'mg_kir.png').convert('RGBA'); k = .50; g = g.resize((round(g.width * k), round(g.height * k)), Image.LANCZOS); p = 58; w = 780
    p = next(p for p in range(62, 20, -1) if U.ImageFont.truetype(U.F, p).getlength(TAG[dil]) <= w * .86); t, tb = U.yazi(TAG[dil], p, ((255, 246, 214), (255, 206, 70)), (62, 26, 12), max(3, round(p * .09)), max(2, round(p * .06))); t = kirp(t)
    sx = int((26 + 80) * q * k); hw = w + int(52 * q * k); s = Image.new('RGBA', (hw, g.height)); s.paste(g.crop((0, 0, sx, g.height)), (0, 0)); s.paste(g.crop((g.width - sx, 0, g.width, g.height)), (hw - sx, 0)); s.paste(g.crop((sx, 0, g.width - sx, g.height)).resize((hw - 2 * sx, g.height), Image.LANCZOS), (sx, 0)); s = s.resize((hw, int(g.height * .74)), Image.LANCZOS); yb = int(268 * q * k * .74); top = lo.height + yb - 10; y = (H - top) // 2 - 6
    z.alpha_composite(s, (cx - hw // 2, y + lo.height - 26)); golge(z, lo, cx - lo.width // 2, y, 22, 16, .55); z.alpha_composite(t, (cx - t.width // 2, y + lo.height - 26 + int(18 * q * k * .74) + (yb - t.height) // 2)); return z.convert('RGB').resize((1024, 500), Image.LANCZOS)
if __name__ == '__main__':
    cik = sys.argv[1]; os.makedirs(cik, exist_ok=True)
    for d in (sys.argv[2].split(',') if len(sys.argv) > 2 else TAG): ciz(d).save(f'{cik}/play_{d}_one_cikan_1024x500.jpg', quality=95, subsampling=0)
