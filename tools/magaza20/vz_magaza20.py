# -*- coding: utf-8 -*-
"""Vizir 2.0 magaza kareleri: oyunun kendi 3B sahnesi tam ekran; baslik, ustten akan balin uzerinde (bal.py), yaninda 3B Vizir.
Ham kareler cekimde 'kenar' ile ustte bos yer birakilarak alinir. Ari pozlari: ari/*.png (tools/magaza20/ari_uret.py)
python3 vz_magaza20.py <ham klasoru> <cikti> [diller]"""
import sys, os
import numpy as np
from PIL import Image, ImageDraw, ImageFont, ImageFilter
K = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, K); import bal as B
F = K + '/../../Vizir/Assets/Vizir/Resources/Fonts/Baloo2-ExtraBold.ttf'; ARI = K + '/ari/'
BOY = {"ios69": (1290, 2796), "play": (1080, 1920), "ipad": (2064, 2752), "tab": (1440, 2560)}
KAHVE = (78, 38, 8)
# balin duz kenari (yukseklik orani), yazi alaninin tavani
UST = {"ios69": (.128, .030), "play": (.120, .010), "ipad": (.104, .008), "tab": (.118, .010)}
# ustte logo ya da pencere basligi olan sahnelerde bal kisa damlar: yazinin uzerine inmez
KISAB = ('ev', 'petek', 'harita', 'mektup', 'koy'); KISA = ((.297, .024, .046), (.728, .022, .036))
# sahne: (ad, ari pozu, ari merkezi x orani, y (bal kenarina gore, genislik orani), boy orani, dondurme, tohum)
SAHNE = [("kelime", "uc_sol", .787, .094, .195, 0, 3), ("cicek", "dusun", .787, .094, .195, 0, 5), ("mektup", "kralice", .787, .094, .195, 0, 8), ("koy", "sevin", .787, .094, .195, 0, 11), ("gece", "uc_sag", .787, .094, .195, 0, 14), ("ev", None, 0, 0, 0, 0, 17), ("petek", "el", .787, .094, .195, 0, 21), ("harita", "uc_sag", .787, .094, .195, 0, 25)]
YAZI = {
 'tr': dict(kelime=('Kelimeyi çiz,', 'arıyı uçur!'), cicek=('Bütün çiçeklere', 'uğrayabilir misin?'), mektup=('Her gün yeni mektup:', 'gizli kelimeyi bul'), koy=('Bal topla,', 'arı köyünü kur!'), gece=('Bitmeyen gece:', 'Uzun Uçuş'), ev=('Süre yok, can yok:', 'keyfine bak'), petek=('Her harfe', 'kelimeler bul'), harita=('Yüzlerce bölüm,', '25 çiçekli çayır')),
 'en': dict(kelime=('Draw a word,', 'fly the bee!'), cicek=('Can you visit', 'every flower?'), mektup=('A new letter daily:', 'find the secret word'), koy=('Gather honey,', 'build a bee village!'), gece=('An endless night:', 'Long Flight'), ev=('No timers, no lives:', 'just relax'), petek=('Find words', 'for every letter'), harita=('Hundreds of levels,', '25 flower meadows')),
 'de': dict(kelime=('Zeichne ein Wort,', 'lass die Biene fliegen!'), cicek=('Schaffst du es', 'zu jeder Blume?'), mektup=('Jeden Tag ein Brief:', 'finde das Geheimwort'), koy=('Sammle Honig,', 'baue ein Bienendorf!'), gece=('Eine endlose Nacht:', 'der Lange Flug'), ev=('Ohne Zeitdruck:', 'einfach entspannen'), petek=('Finde Wörter', 'zu jedem Buchstaben'), harita=('Hunderte Level,', '25 Blumenwiesen')),
 'es': dict(kelime=('Dibuja una palabra', '¡y haz volar a la abeja!'), cicek=('¿Podrás visitar', 'todas las flores?'), mektup=('Una carta cada día:', 'halla la palabra secreta'), koy=('Reúne miel y', '¡crea tu pueblo!'), gece=('Una noche sin fin:', 'Vuelo Largo'), ev=('Sin prisas ni vidas:', 'solo relájate'), petek=('Encuentra palabras', 'con cada letra'), harita=('Cientos de niveles,', '25 praderas en flor')),
}
def _yazi(s, p, ic, cizgi, golge):
    q = 2; f = ImageFont.truetype(F, p * q); c = cizgi * q; l, t, r, b = f.getbbox(s, stroke_width=c); a, d = f.getmetrics(); w, h = r - l + 40, a + d + 2 * c + 40
    def m(k): i = Image.new('L', (w, h), 0); ImageDraw.Draw(i).text((20 - l, 20 + c), s, font=f, fill=255, stroke_width=k, stroke_fill=255); return i
    ma, mb = m(0), m(c); bb = ma.getbbox(); g = Image.new('RGB', (1, h))
    for y in range(h): k = min(1, max(0, (y - bb[1]) / max(1, bb[3] - bb[1]))); g.putpixel((0, y), tuple(round(ic[0][i] + (ic[1][i] - ic[0][i]) * k) for i in range(3)))
    al = np.maximum(np.array(mb), np.roll(np.array(mb), golge * q, 0)); im = Image.new('RGBA', (w, h), KAHVE + (0,)); im.putalpha(Image.fromarray(al)); d_ = g.resize((w, h)).convert('RGBA'); d_.putalpha(ma); im.alpha_composite(d_); return im.resize((w // q, h // q), Image.LANCZOS), (a + 20 + c) // q
def _sig(s, p, w):
    while ImageFont.truetype(F, p).getlength(s) > w and p > 14: p -= 1
    return p
def baslik(z, boy, n, dil):
    W, H = z.size; ad, poz, ax, ay, ab, don, toh = SAHNE[n]; kenar, tavan = UST[boy]; h = int(H * kenar); im = B.bal(W, h, toh, L=B.dizi(toh, KISA) if ad in KISAB else B.dizi(toh)); g = B.golge(im, W); z.alpha_composite(Image.fromarray(g).crop((0, 0, W, min(H, g.shape[0])))); z.alpha_composite(Image.fromarray(im).crop((0, 0, W, min(H, im.shape[0]))))
    a, b = YAZI[dil][ad]; alan = h - int(H * tavan); en = W * (.94 if boy in ('ios69', 'play') else .86); p2 = _sig(b, int(min(alan * .50, W * (.118 if boy == 'ios69' else .112 if boy == 'play' else .094))), en); p1 = _sig(a, int(min(alan * .40, p2 * .82)), en); top = p1 * .98 + p2 * .92; y = int(H * tavan + (alan - top) / 2 + alan * .02)
    for s, p, r in ((a, p1, ((255, 252, 238), (255, 240, 200))), (b, p2, ((255, 255, 255), (255, 246, 214)))):
        t, tb = _yazi(s, p, r, max(3, round(p * .085)), max(2, round(p * .055))); z.alpha_composite(t, ((W - t.width) // 2, max(0, int(y + p * .74 - tb)))); y += int(p1 * .98) if s == a else 0
    if poz:
        n_ = int(W * ab * (1 if boy in ('ios69', 'play') else .80)); ar = Image.open(f'{ARI}{poz}.png').convert('RGBA'); ar = ar.crop(ar.getbbox()); k = n_ / max(ar.size); ar = ar.resize((round(ar.width * k), round(ar.height * k)), Image.LANCZOS)
        if don: ar = ar.rotate(don, Image.BICUBIC, expand=True)
        x0, y0 = int(W * ax - ar.width / 2), int(h + W * ay - ar.height / 2); go = Image.new('RGBA', (W, H)); m = Image.new('L', (W, H), 0); m.paste(ar.getchannel('A').point(lambda v: v * 120 // 255), (x0 + n_ // 40, y0 + n_ // 14)); go = Image.new('RGBA', (W, H), (60, 30, 4, 255)); go.putalpha(m.filter(ImageFilter.GaussianBlur(n_ // 22))); z.alpha_composite(go); kat = Image.new('RGBA', (W, H)); kat.paste(ar, (x0, y0)); z.alpha_composite(kat)
    return z
# tam boy pencereli sahneler: pencerenin tabelasi balin altinda kalmasin diye kare bu kadar piksel asagi oturur
KAYDIR = {('play', 'petek'): 106, ('play', 'harita'): 125, ('tab', 'petek'): 148, ('tab', 'harita'): 173, ('ipad', 'petek'): 182, ('ipad', 'harita'): 207}
def kare(a):
    ham, cik, boy, dil, n = a; f = f'{ham}/{boy}_{dil}_{SAHNE[n][0]}.jpg'; e = f'{ham}/{boy}ev_{dil}_ev.jpg'
    if SAHNE[n][0] == 'ev' and os.path.exists(e): f = e      # ana sayfa kisa pencerede cekilir (logo balin altinda kalmasin): kare alta oturur, ustteki bosluk gokyuzuyle dolar, onu da bal orter
    if not os.path.exists(f): return 'YOK ' + f
    im = Image.open(f).convert('RGBA')
    if f == e:
        W, H = BOY[boy]; ust = H - im.height; assert im.width == W and 0 < ust < H * UST[boy][0], (f, im.size); z = Image.new('RGBA', (W, H)); z.paste(im.crop((0, 0, W, 6)).resize((W, ust + 2), Image.BILINEAR).filter(ImageFilter.GaussianBlur(9)), (0, 0)); z.paste(im, (0, ust)); im = z
    if im.size != BOY[boy]: im = im.resize(BOY[boy], Image.LANCZOS)
    k = KAYDIR.get((boy, SAHNE[n][0]), 0)
    if k: z = Image.new('RGBA', im.size); z.paste(im.crop((0, 0, im.width, 4)).resize((im.width, k + 2), Image.BILINEAR), (0, 0)); z.paste(im.crop((0, 0, im.width, im.height - k)), (0, k)); im = z
    baslik(im, boy, n, dil).convert('RGB').save(f'{cik}/{boy}_{dil}_{n + 1}.jpg', quality=92, subsampling=0); return None
if __name__ == '__main__':
    if len(sys.argv) < 3:       # hizli deneme
        a = Image.open('/tmp/vzk2/t_tr_n97.jpg').convert('RGBA').resize((1290, 2792), Image.LANCZOS); z = Image.new('RGBA', (1290, 2796), (120, 180, 90, 255)); z.paste(a, (0, 380)); baslik(z, 'ios69', int(sys.argv[1]) if len(sys.argv) > 1 else 0, 'tr').convert('RGB').resize((645, 1398), Image.LANCZOS).save('/tmp/_vzd.jpg', quality=90); sys.exit()
    ham, cik = sys.argv[1:3]; diller = sys.argv[3].split(',') if len(sys.argv) > 3 else list(YAZI); os.makedirs(cik, exist_ok=True)
    from concurrent.futures import ProcessPoolExecutor
    with ProcessPoolExecutor(2) as h: S = [x for x in h.map(kare, [(ham, cik, b, d, n) for b in BOY for d in diller for n in range(len(SAHNE))]) if x]
    print('tamam', len(os.listdir(cik)), 'eksik', len(S), S[:4])
