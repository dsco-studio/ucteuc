# Google Play one cikan gorsel (1024x500), Vizir 2.0: 3B bahce + ustte akan bal + logo + 3B Vizir. python3 one_cikan.py <cikti> [diller]
import sys, os, numpy as np
from PIL import Image, ImageFilter
K = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, K); import bal as B
ART = K + '/../../Vizir/Assets/Vizir/Resources/Art/'; ARI = K + '/ari/'; W, H = 2048, 1000
kirp = lambda i: i.crop(i.getchannel('A').point(lambda v: 255 if v > 16 else 0).getbbox())
def golge(can, im, x, y, r, dy, k, ink=(50, 26, 4)):
    a = Image.new('L', can.size, 0); a.paste(im.getchannel('A'), (x, y + dy)); s = Image.new('RGBA', can.size, ink + (0,)); s.putalpha(a.filter(ImageFilter.GaussianBlur(r)).point(lambda v: int(v * k))); can.alpha_composite(s); can.alpha_composite(im, (x, y))
def ciz(dil):
    z = Image.open(K + '/one_cikan_zemin.jpg').convert('RGBA'); w, h = z.size; en = 2350; yy = int(h * .105); z = z.crop(((w - en) // 2 + 150, yy, (w + en) // 2 + 150, yy + en * H // W)).resize((W, H), Image.LANCZOS)
    L = B.dizi(9, uzun=((.055, .017, .050), (.505, .019, .085), (.955, .018, .060))); L = [(x, r * .62, u * .62) for x, r, u in L]; hb = int(H * .105); im = B.bal(W, hb, 9, L=L); g = B.golge(im, W, kay=.006, bul=.008); z.alpha_composite(Image.fromarray(g).crop((0, 0, W, min(H, g.shape[0])))); z.alpha_composite(Image.fromarray(im).crop((0, 0, W, min(H, im.shape[0]))))
    lo = kirp(Image.open(ART + f'logo_{"tr" if dil == "tr" else "en"}.png').convert('RGBA')); k = min(960 / lo.width, 640 / lo.height); lo = lo.resize((round(lo.width * k), round(lo.height * k)), Image.LANCZOS); golge(z, lo, 560 - lo.width // 2, 555 - lo.height // 2, 22, 16, .60)
    ar = kirp(Image.open(ARI + 'uc_sag.png').convert('RGBA')); k = 800 / ar.height; ar = ar.resize((round(ar.width * k), 800), Image.LANCZOS); golge(z, ar, 1560 - ar.width // 2, 575 - 400, 30, 40, .42); return z.convert('RGB').resize((1024, 500), Image.LANCZOS)
if __name__ == '__main__':
    cik = sys.argv[1]; os.makedirs(cik, exist_ok=True)
    for d in (sys.argv[2].split(',') if len(sys.argv) > 2 else ('tr', 'en', 'de', 'es')): ciz(d).save(f'{cik}/play_{d}_one_cikan_1024x500.jpg', quality=95, subsampling=0)
