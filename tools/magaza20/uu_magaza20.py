# -*- coding: utf-8 -*-
"""Ucte Uc 2.0 magaza kareleri: oyunun kendi 3B sahnesi tam ekran; baslik, iple asili boyali ahsap tabelada (oyundaki blok dili).
Ham kareler cekimde 'kenar' ile ustte bos yer birakilarak alinir. Tabela resimleri: tools/art/arayuz/mag_tabela.py -> tabela/*.png
python3 uu_magaza20.py <ham klasoru> <cikti> [diller]"""
import sys, os, math
import numpy as np, cv2
from PIL import Image, ImageDraw, ImageFont, ImageFilter
K = os.path.dirname(os.path.abspath(__file__)); RES = K + '/../../UcteUc/Assets/UcteUc/Resources/'; F = RES + 'Fonts/Rowdies-Bold.ttf'; T = os.environ.get('TABELA', '/home/claude/uu_ui/ui/')
BOY = {"ios69": (1290, 2796), "play": (1080, 1920), "ipad": (2064, 2752), "tab": (1440, 2560)}
YER = {"ios69": (.026, .905, .0935), "play": (.016, .86, .098), "ipad": (.018, .70, .098), "tab": (.016, .80, .098)}      # tabelanin ust kenari (yukseklik orani), eni (genislik orani), boyu (yukseklik orani)
def yazi(s, punto, ic, dis, cizgi, golge):
    """boyali ahsaba kabartma yazi: kalin koyu kenar, ustten alta hafif gecisli dolgu"""
    q = 2; f = ImageFont.truetype(F, punto * q); c = cizgi * q; l, t, r, b = f.getbbox(s, stroke_width=c); a, d = f.getmetrics(); w, h = r - l + 40, a + d + 2 * c + 40
    def m(k): i = Image.new('L', (w, h), 0); ImageDraw.Draw(i).text((20 - l, 20 + c), s, font=f, fill=255, stroke_width=k, stroke_fill=255); return i
    ma, mb = m(0), m(c); bb = ma.getbbox(); g = Image.new('RGB', (1, h))
    for y in range(h): k = min(1, max(0, (y - bb[1]) / max(1, bb[3] - bb[1]))); g.putpixel((0, y), tuple(round(ic[0][i] + (ic[1][i] - ic[0][i]) * k) for i in range(3)))
    im = Image.new('RGBA', (w, h), dis + (0,)); al = Image.new('L', (w, h), 0); al.paste(mb, (0, golge * q)); al = Image.fromarray(np.maximum(np.array(al), np.array(mb))); im.putalpha(al); d_ = g.resize((w, h)).convert('RGBA'); d_.putalpha(ma); im.alpha_composite(d_); return im.resize((w // q, h // q), Image.LANCZOS), (a + 20 + c) // q
def tabela(z, boy, renk, iki):
    W, H = z.size; ust, en, by = YER[boy]; tw, th = int(W * en), int(H * by); im = Image.open(f'{T}mg_{renk}.png').convert('RGBA'); q = 1.35; pay, pu = 26 * q, 26 * .7 * q
    # dilimli buyutme: koseler bozulmadan istenen boya getirilir
    bw, bh = 1010 * q, 268 * q; o = th / bh; im = im.resize((round(im.width * o), round(im.height * o)), Image.LANCZOS); k = o * q; sx = int((26 + 80) * k); hedef = tw + int(2 * 26 * k); g = Image.new('RGBA', (hedef, im.height)); g.paste(im.crop((0, 0, sx, im.height)), (0, 0)); g.paste(im.crop((im.width - sx, 0, im.width, im.height)), (hedef - sx, 0)); g.paste(im.crop((sx, 0, im.width - sx, im.height)).resize((hedef - 2 * sx, im.height), Image.LANCZOS), (sx, 0))
    x0 = (W - hedef) // 2; y0 = int(H * ust - 18.2 * k); ip = Image.open(T + 'mg_ip.png').convert('RGBA'); iw = max(10, int(W * .019)) if boy != 'ipad' else int(W * .014); ip = ip.resize((iw, round(ip.height * iw / ip.width)), Image.LANCZOS); iy = int(H * ust + th * .06)
    for fx in (.17, .83):
        px = int(W / 2 + (fx - .5) * tw - iw / 2); y = iy - ip.height
        while y + ip.height > 0: z.alpha_composite(ip.crop((0, max(0, -y), iw, ip.height)), (px, max(0, y))); y -= ip.height
    z.alpha_composite(g, (x0, max(0, y0)) if y0 >= 0 else (x0, 0))
    # yazi: iki satir, alana sigan en buyuk punto
    ic = tw * .90; p1 = int(th * .285); p2 = int(th * .36)
    def sig(s, p, w):
        while ImageFont.truetype(F, p).getlength(s) > w and p > 14: p -= 1
        return p
    p1 = sig(iki[0], p1, ic); p2 = sig(iki[1], p2, ic); p1 = min(p1, int(p2 * .92)); top = p1 * 1.02 + p2; yy = int(H * ust + (th - top) / 2 - th * .015)
    for s, p, r in ((iki[0], p1, ((255, 252, 240), (255, 236, 206))), (iki[1], p2, ((255, 236, 130), (255, 196, 44)))):
        t, tb = yazi(s, p, r, (62, 26, 12), max(2, round(p * .085)), max(2, round(p * .055))); z.alpha_composite(t, ((W - t.width) // 2, int(yy + p * .80 - tb + p * .02))); yy += int(p1 * 1.02) if s == iki[0] else 0
    return z
if __name__ == '__main__':
    a = Image.open('/tmp/uuk1/t_tr_b36.jpg').convert('RGBA').resize((1290, 2792), Image.LANCZOS); z = Image.new('RGBA', (1290, 2796), (240, 200, 150, 255)); z.paste(a.crop((0, 0, 1290, 330)).transpose(Image.FLIP_TOP_BOTTOM), (0, 0)); z.paste(a, (0, 330)); tabela(z, 'ios69', 'kir', ('Aynı üçü bul,', 'rafa gönder!')).convert('RGB').resize((645, 1398), Image.LANCZOS).save('/tmp/_uud.jpg', quality=90)
