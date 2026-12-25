# -*- coding: utf-8 -*-
"""Ucte Uc 2.0 magaza kareleri: oyunun kendi 3B sahnesi tam ekran; baslik, iple asili boyali ahsap tabelada (oyundaki blok dili).
Ham kareler cekimde 'kenar' ile ustte bos yer birakilarak alinir. Tabela resimleri: tools/art/arayuz/mag_tabela.py -> tabela/*.png
python3 uu_magaza20.py <ham klasoru> <cikti> [diller]"""
import sys, os, math
import numpy as np, cv2
from PIL import Image, ImageDraw, ImageFont, ImageFilter
K = os.path.dirname(os.path.abspath(__file__)); RES = K + '/../../UcteUc/Assets/UcteUc/Resources/'; F = RES + 'Fonts/Rowdies-Bold.ttf'; T = K + '/tabela/'
BOY = {"ios69": (1290, 2796), "play": (1080, 1920), "ipad": (2064, 2752), "tab": (1440, 2560)}
YER = {"ios69": (.0215, .915, .0935), "play": (.014, .88, .102), "ipad": (.006, .70, .083), "tab": (.014, .82, .100)}      # tabelanin ust kenari (yukseklik orani), eni (genislik orani), boyu (yukseklik orani)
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
    ic = tw * .92; p1 = int(th * .32); p2 = int(th * .41)
    def sig(s, p, w):
        while ImageFont.truetype(F, p).getlength(s) > w and p > 14: p -= 1
        return p
    p1 = sig(iki[0], p1, ic); p2 = sig(iki[1], p2, ic); p1 = min(p1, int(p2 * .92)); top = p1 * .98 + p2; yy = int(H * ust + (th - top) / 2 - th * .03)
    for s, p, r in ((iki[0], p1, ((255, 252, 240), (255, 236, 206))), (iki[1], p2, ((255, 236, 130), (255, 196, 44)))):
        t, tb = yazi(s, p, r, (62, 26, 12), max(2, round(p * .085)), max(2, round(p * .055))); z.alpha_composite(t, ((W - t.width) // 2, int(yy + p * .80 - tb + p * .02))); yy += int(p1 * .98) if s == iki[0] else 0
    return z
# sahne: (ad, tabela rengi)
SAHNE = [('uclu', 'kir'), ('ev', 'teal'), ('dolu', 'mav'), ('musteri', 'teal'), ('engel', 'tur'), ('dukkanlar', 'kir'), ('hafta', 'mor'), ('sakin', 'yes')]
YAZI = {
 'tr': dict(uclu='Aynı üçü bul,|rafa gönder!', ev='Çarşıya|hoş geldin!', dolu='Raf dolmadan|bitirebilir misin?', musteri='Müşteriyi bekletme,|bahşişi kap!', engel='Zincir, çuval, ip:|hepsini çöz!', dukkanlar='16 dükkân,|yüzlerce bölüm', hafta='Her hafta öne çıkan|yeni bir dükkân', sakin='Süre yok, can yok:|keyfine bak'),
 'en': dict(uclu='Find three alike,|send them to the shelf!', ev='Welcome to|the bazaar!', dolu='Can you finish before|the shelf is full?', musteri='Serve your customers,|earn a longer shelf!', engel='Chains, sacks, ropes:|untangle them all!', dukkanlar='16 shops,|hundreds of levels', hafta='A new shop in the|spotlight every week', sakin='No timer, no lives:|just relax'),
 'de': dict(uclu='Finde drei gleiche,|ab ins Regal!', ev='Willkommen|im Basar!', dolu='Schaffst du es, bevor|das Regal voll ist?', musteri='Bediene Kunden,|verdiene Trinkgeld!', engel='Ketten, Säcke, Seile:|löse jeden Knoten!', dukkanlar='16 Läden,|Hunderte Level', hafta='Jede Woche ein|Laden im Mittelpunkt', sakin='Kein Timer, keine Leben:|einfach entspannen'),
 'es': dict(uclu='Encuentra tres iguales,|¡y al estante!', ev='¡Bienvenido|al bazar!', dolu='¿Podrás terminar antes|de llenar el estante?', musteri='Atiende al cliente|¡y gana propina!', engel='Cadenas, sacos, cuerdas:|¡desenreda todo!', dukkanlar='16 tiendas,|cientos de niveles', hafta='Cada semana,|una tienda especial', sakin='Sin tiempo, sin vidas:|solo relájate'),
 'fr': dict(uclu='Trouvez trois pareils,|et sur l’étagère !', ev='Bienvenue|au bazar !', dolu='Finirez-vous avant que|l’étagère soit pleine ?', musteri='Servez les clients,|gagnez un pourboire !', engel='Chaînes, sacs, cordes :|démêlez tout !', dukkanlar='16 boutiques,|des centaines de niveaux', hafta='Chaque semaine,|une boutique à l’honneur', sakin='Sans chrono, sans vies :|détendez-vous'),
 'it': dict(uclu='Trovane tre uguali,|e via sullo scaffale!', ev='Benvenuto|al bazar!', dolu='Ce la fai prima che lo|scaffale si riempia?', musteri='Servi i clienti,|guadagna la mancia!', engel='Catene, sacchi, corde:|sciogli ogni nodo!', dukkanlar='16 botteghe,|centinaia di livelli', hafta='Ogni settimana,|una bottega speciale', sakin='Senza tempo, senza vite:|solo relax'),
 'pt': dict(uclu='Ache três iguais|e leve à prateleira!', ev='Bem-vindo|ao bazar!', dolu='Dá para terminar antes|de encher a prateleira?', musteri='Atenda o cliente|e ganhe gorjeta!', engel='Correntes, sacos, cordas:|desate tudo!', dukkanlar='16 lojas,|centenas de níveis', hafta='Toda semana,|uma loja em destaque', sakin='Sem tempo, sem vidas:|só relaxe'),
 'az': dict(uclu='Eyni üçünü tap,|rəfə göndər!', ev='Bazara|xoş gəldin!', dolu='Rəf dolmadan|bitirə bilərsən?', musteri='Müştərini gözlətmə,|bəxşişi qazan!', engel='Zəncir, kisə, ip:|hamısını aç!', dukkanlar='16 dükan,|yüzlərlə bölmə', hafta='Hər həftə önə çıxan|yeni bir dükan', sakin='Vaxt yox, can yox:|kefinə bax'),
}
def kare(a):
    ham, cik, boy, dil, n = a; ad, renk = SAHNE[n]; f = f'{ham}/{boy}_{dil}_{ad}.jpg'
    if not os.path.exists(f): return 'YOK ' + f
    im = Image.open(f).convert('RGBA')
    W, H = BOY[boy]
    if im.width == W and im.height > H: im = im.crop((0, 0, W, H))       # ana sayfa uzun pencerede cekilir (plan/uu-ev.json): logo, ustanin yuzunu ortmesin; alttaki sekme sirasi kesilir
    if im.size != BOY[boy]: im = im.resize(BOY[boy], Image.LANCZOS)
    tabela(im, boy, renk, YAZI[dil][ad].split('|')).convert('RGB').save(f'{cik}/{boy}_{dil}_{n + 1}.jpg', quality=92, subsampling=0); return None
if __name__ == '__main__':
    ham, cik = sys.argv[1:3]; diller = sys.argv[3].split(',') if len(sys.argv) > 3 else list(YAZI); os.makedirs(cik, exist_ok=True)
    from concurrent.futures import ProcessPoolExecutor
    with ProcessPoolExecutor(2) as h: S = [x for x in h.map(kare, [(ham, cik, b, d, n) for b in BOY for d in diller for n in range(len(SAHNE))]) if x]
    print('tamam', len(os.listdir(cik)), 'eksik', len(S), S[:4])
