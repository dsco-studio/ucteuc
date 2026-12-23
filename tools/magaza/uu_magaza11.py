"""Ucte Uc 1.1 magaza gorselleri (bu oyuna ozgu duzen): cizgili tezgah tentesi + altin cerceveli levha + telefon + buyuk karolar.
python3 tools/magaza/uu_magaza11.py <ekran_klasoru> <cikti> [dil,dil]   (ekranlar: ekran dali, <dil>_mag_*.jpg, 1080x2340)"""
import sys, os, math
from PIL import Image, ImageDraw, ImageFont, ImageFilter
S, O = sys.argv[1:3]; os.makedirs(O, exist_ok=True); K = os.path.dirname(os.path.abspath(__file__)) + '/../../UcteUc/Assets/UcteUc/Resources/'; A = K + 'Art/'; F = K + 'Fonts/Rowdies-Bold.ttf'
LAC = (27, 31, 75); KREM = (255, 246, 227); ALTIN = (242, 180, 60); ALTIN2 = (176, 118, 26)
KIR, TEAL, MOR, YES, TUR = (200, 56, 48), (18, 124, 130), (110, 66, 160), (40, 140, 88), (222, 112, 36)
SAHNE = [('mag_raf190', KIR, ('es_kuyum_00', 'es_kuyum_02'), None), ('mag_raf225', TEAL, ('es_saat_01', 'es_saat_00'), 'pamuk_think'), ('mag_dukkanlar', MOR, ('es_cicek_01', 'es_firin_06'), None), ('mag_raf36', TUR, ('es_lokum_01', 'es_cay_00'), None),
         ('mag_raf75', YES, ('es_bakir_00', 'es_nazar_00'), None), ('mag_hafta', KIR, ('es_antika_00', 'es_kervan_00'), None), ('mag_raf430', TEAL, ('es_oyuncak_00', 'es_oyuncak_03'), None), ('mag_ana', MOR, ('es_sahaf_05', 'es_kahve_00'), None)]
Y = {
 'tr': ['Aynı üçü bul,|rafa gönder!', 'Raf dolmadan|bitirebilir misin?', '16 dükkân,|yüzlerce bölüm', 'Müşteriyi bekletme,|bahşişi kap!', 'Zincir, çuval, ip:|hepsini çöz!', 'Her hafta öne çıkan|yeni bir dükkân', 'Süre yok, can yok:|keyfine bak', 'Çarşıya|hoş geldin!'],
 'en': ['Find three alike,|send them to the shelf!', 'Can you finish before|the shelf is full?', '16 shops,|hundreds of levels', 'Serve your customers,|earn a longer shelf!', 'Chains, sacks, ropes:|untangle them all!', 'A new shop in the|spotlight every week', 'No timer, no lives:|just relax', 'Welcome to|the bazaar!'],
 'de': ['Finde drei gleiche,|ab ins Regal!', 'Schaffst du es, bevor|das Regal voll ist?', '16 Läden,|Hunderte Level', 'Bediene Kunden,|verdiene Trinkgeld!', 'Ketten, Säcke, Seile:|löse jeden Knoten!', 'Jede Woche ein|Laden im Mittelpunkt', 'Kein Timer, keine Leben:|einfach entspannen', 'Willkommen|im Basar!'],
 'es': ['Encuentra tres iguales,|¡y al estante!', '¿Podrás terminar antes|de llenar el estante?', '16 tiendas,|cientos de niveles', 'Atiende al cliente|¡y gana propina!', 'Cadenas, sacos, cuerdas:|¡desenreda todo!', 'Cada semana,|una tienda especial', 'Sin tiempo, sin vidas:|solo relájate', '¡Bienvenido|al bazar!'],
 'fr': ['Trouvez trois pareils,|et sur l’étagère !', 'Finirez-vous avant que|l’étagère soit pleine ?', '16 boutiques,|des centaines de niveaux', 'Servez les clients,|gagnez un pourboire !', 'Chaînes, sacs, cordes :|démêlez tout !', 'Chaque semaine,|une boutique à l’honneur', 'Sans chrono, sans vies :|détendez-vous', 'Bienvenue|au bazar !'],
 'it': ['Trovane tre uguali,|e via sullo scaffale!', 'Ce la fai prima che lo|scaffale si riempia?', '16 botteghe,|centinaia di livelli', 'Servi i clienti,|guadagna la mancia!', 'Catene, sacchi, corde:|sciogli ogni nodo!', 'Ogni settimana,|una bottega speciale', 'Senza tempo, senza vite:|solo relax', 'Benvenuto|al bazar!'],
 'pt': ['Ache três iguais|e leve à prateleira!', 'Dá para terminar antes|de encher a prateleira?', '16 lojas,|centenas de níveis', 'Atenda o cliente|e ganhe gorjeta!', 'Correntes, sacos, cordas:|desate tudo!', 'Toda semana,|uma loja em destaque', 'Sem tempo, sem vidas:|só relaxe', 'Bem-vindo|ao bazar!'],
 'az': ['Eyni üçünü tap,|rəfə göndər!', 'Rəf dolmadan|bitirə bilərsən?', '16 dükan,|yüzlərlə bölmə', 'Müştərini gözlətmə,|bəxşişi qazan!', 'Zəncir, kisə, ip:|hamısını aç!', 'Hər həftə önə çıxan|yeni bir dükan', 'Vaxt yox, can yox:|kefinə bax', 'Bazara|xoş gəldin!'],
}
def kapla(im, W, H, y=.5): r = max(W / im.width, H / im.height); im = im.resize((math.ceil(im.width * r), math.ceil(im.height * r)), Image.LANCZOS); a, b = (im.width - W) // 2, int((im.height - H) * y); return im.crop((a, b, a + W, b + H))
def font(s, b, w):
    f = ImageFont.truetype(F, b)
    while f.getlength(s) > w and b > 20: b -= 2; f = ImageFont.truetype(F, b)
    return f
def tente(W, h, renk):
    """cizgili, tirtikli kenarli tente (2x ornekleme)"""
    q = 2; n = 9; sw = W * q / n; dil = int(sw * .52); im = Image.new('RGBA', (W * q, h * q + dil), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    for i in range(n):
        r = renk if i % 2 == 0 else KREM; x0, x1 = i * sw, (i + 1) * sw; d.rectangle((x0, 0, x1, h * q), fill=r + (255,)); d.pieslice((x0, h * q - dil, x1, h * q + dil), 0, 180, fill=r + (255,))
        k = tuple(int(v * .82) for v in r); d.line([(x0 + (x1 - x0) * t / 24, h * q + math.sin(math.pi * t / 24) * dil) for t in range(25)], fill=k + (255,), width=max(4, W // 180))
    im = im.resize((W, h + dil // q), Image.LANCZOS); g = Image.new('RGBA', im.size, (0, 0, 0, 0)); gd = ImageDraw.Draw(g)
    for y in range(im.height): t = y / im.height; gd.line((0, y, W, y), fill=(0, 0, 0, int(95 * (1 - t) ** 1.6)) if t < .7 else (255, 255, 255, int(26 * (t - .7) / .3)))
    m = im.getchannel('A'); im.alpha_composite(g); im.putalpha(m); return im
def karo(ad, b):
    k = Image.open(A + 'karo.png').convert('RGBA').resize((b, b), Image.LANCZOS); i = Image.open(A + ad + '.png').convert('RGBA'); s = int(b * .68); i = i.resize((s, s), Image.LANCZOS); k.alpha_composite(i, ((b - s) // 2, (b - s) // 2 - int(b * .03))); return k
def golge(im, p, a=120):
    o = Image.new('RGBA', (im.width + 4 * p, im.height + 4 * p), (0, 0, 0, 0)); m = Image.new('L', o.size, 0); m.paste(im.getchannel('A').point(lambda v: v * a // 255), (2 * p, 2 * p + p)); s = Image.new('RGBA', o.size, (8, 8, 30, 255)); s.putalpha(m.filter(ImageFilter.GaussianBlur(p))); o.alpha_composite(s); o.alpha_composite(im, (2 * p, 2 * p)); return o
def yaz(z, im, x, y): z.alpha_composite(im.crop((max(0, -x), max(0, -y), min(im.width, z.width - x), min(im.height, z.height - y))), (max(0, x), max(0, y)))
def yap(l, i, W, H, ad):
    ek, renk, ikili, usta = SAHNE[i]; dar = W / H < .5; zem = kapla(Image.open(A + 'bg_home.png').convert('RGB'), W // 6, H // 6, .3).filter(ImageFilter.GaussianBlur(5)).resize((W, H), Image.BICUBIC); z = Image.blend(zem, Image.new('RGB', (W, H), tuple(int(a * .35 + b * .65) for a, b in zip(renk, LAC))), .5).convert('RGBA')
    p = next(q for q in (f'{S}/{l}_{ek}.jpg', f'{S}/{l}_{ek}.png') if os.path.exists(q)); s = Image.open(p).convert('RGB'); pw = int(W * (.80 if dar else (.88 if s.width / s.height > .6 else .66) if W / H < .6 else .70)); ph = round(pw * s.height / s.width); s = s.resize((pw, ph), Image.LANCZOS); px = (W - pw) // 2; py = int(H * (.238 if dar else .222 if W / H < .6 and s.width / s.height > .6 else .262)); rd = pw // 11; fr = W // 62
    g = Image.new('RGBA', (W, H)); ImageDraw.Draw(g).rounded_rectangle((px - fr, py - fr + W // 36, px + pw + fr, py + ph + fr + W // 36), rd + fr, fill=(5, 5, 24, 170)); z.alpha_composite(g.filter(ImageFilter.GaussianBlur(W // 34))); q = 2
    ce = Image.new('RGBA', ((pw + 2 * fr) * q, (ph + 2 * fr) * q)); cd = ImageDraw.Draw(ce); cd.rounded_rectangle((0, 0, ce.width - 1, ce.height - 1), (rd + fr) * q, fill=ALTIN2 + (255,)); e = fr * q // 5; cd.rounded_rectangle((e, e, ce.width - 1 - e, ce.height - 1 - e), (rd + fr) * q - e, fill=ALTIN + (255,)); cd.rounded_rectangle((e * 4, e * 4, ce.width - 1 - e * 4, ce.height - 1 - e * 4), (rd + fr) * q - e * 4, fill=LAC + (255,)); ce = ce.resize((pw + 2 * fr, ph + 2 * fr), Image.LANCZOS)
    mk = Image.new('L', (pw * q, ph * q)); ImageDraw.Draw(mk).rounded_rectangle((0, 0, pw * q - 1, ph * q - 1), rd * q, fill=255); mk = mk.resize((pw, ph), Image.LANCZOS); kat = Image.new('RGBA', (W, H)); kat.paste(ce, (px - fr, py - fr)); kat.paste(s, (px, py), mk); z.alpha_composite(kat)
    # tente + levha
    th = int(H * (.160 if dar else .166)); t = tente(W, th, renk); yaz(z, golge(t, W // 46, 150), -2 * (W // 46), -2 * (W // 46)); d = ImageDraw.Draw(z)
    a, b = Y[l][i].split('|'); lw = int(W * .92); lh = int(W * (.310 if dar else .262)); lx = (W - lw) // 2; ly = int(H * (.030 if dar else .024)); lv = Image.new('RGBA', (lw * q, lh * q)); ld = ImageDraw.Draw(lv); r = lh * q // 5; ld.rounded_rectangle((0, 0, lw * q - 1, lh * q - 1), r, fill=ALTIN2 + (255,)); e = W // 200 * q; ld.rounded_rectangle((e, e, lw * q - 1 - e, lh * q - 1 - e), r - e, fill=ALTIN + (255,)); ld.rounded_rectangle((e * 3, e * 3, lw * q - 1 - e * 3, lh * q - 1 - e * 3), r - e * 3, fill=LAC + (255,)); ld.rounded_rectangle((e * 5, e * 5, lw * q - 1 - e * 5, lh * q - 1 - e * 5), r - e * 5, outline=(74, 82, 150, 255), width=e // 2); lv = lv.resize((lw, lh), Image.LANCZOS); yaz(z, golge(lv, W // 60, 150), lx - 2 * (W // 60), ly - 2 * (W // 60)); d = ImageDraw.Draw(z)
    fa = font(a, int(W * (.078 if dar else .070)), lw * .88); fb = font(b, int(W * (.092 if dar else .082)), lw * .90); top = fa.size + fb.size * 1.12; y0 = ly + (lh - top) / 2; d.text((W / 2, y0 + fa.size * .5), a, font=fa, fill=KREM, anchor='mm'); d.text((W / 2, y0 + fa.size * 1.10 + fb.size * .55), b, font=fb, fill=ALTIN, anchor='mm')
    # buyuk karolar: telefonun alt yanlarinda (oyun gostergelerini kapatmaz)
    ks = int(W * (.235 if dar else .20)); kay = -.135 if i == 7 and dar else 0; yer = [(-.055, (.815 if dar else .74) + kay, -12), (1.055, (.795 if dar else .715) + kay, 11)]   # 8. sahnede dukkan seridini kapatmasin
    for (fx, fy, ac), nm in zip(yer, ikili): kr = golge(karo(nm, ks), W // 90, 140).rotate(ac, Image.BICUBIC, expand=True); x = int(W * (.085 if fx < 0 else .915)) - kr.width // 2; yaz(z, kr, x, int(H * fy) - kr.height // 2)
    if i == 2: hu = Image.open(A + 'pamuk_wink.png').convert('RGBA'); hu = hu.crop(hu.getbbox()); hw = int(W * (.40 if dar else .32)); hu = hu.resize((hw, round(hu.height * hw / hu.width)), Image.LANCZOS); hu = golge(hu, W // 80, 140); yaz(z, hu, W - hu.width + W // 14, H - hu.height + W // 16)
    z.convert('RGB').save(f'{O}/{ad}', quality=92)
def one(l):
    """Play one cikan gorsel 1024x500"""
    W, H = 1024, 500; z = kapla(Image.open(A + 'bg_home.png').convert('RGB'), W, H, .42).convert('RGBA'); g = Image.new('RGBA', (W, H), LAC + (110,)); z.alpha_composite(g); t = tente(W, 62, KIR); yaz(z, golge(t, 14, 140), -28, -28)
    lo = Image.open(A + ('logo_tr.png' if l in ('tr', 'az') else 'logo_en.png')).convert('RGBA'); lo = lo.crop(lo.getbbox()); r = min(420 / lo.width, 330 / lo.height); lo = lo.resize((round(lo.width * r), round(lo.height * r)), Image.LANCZOS); yaz(z, golge(lo, 10, 130), 250 - lo.width // 2 - 20, 270 - lo.height // 2 - 20)
    for nm, x, y, a, b in (('es_kuyum_00', 560, 210, -10, 150), ('es_cay_00', 700, 160, 5, 150), ('es_oyuncak_00', 560, 370, 8, 150), ('es_saat_01', 700, 330, -6, 150)): kr = golge(karo(nm, b), 9, 130).rotate(a, Image.BICUBIC, expand=True); yaz(z, kr, x - kr.width // 2, y - kr.height // 2)
    hu = Image.open(A + 'pamuk_cheer.png').convert('RGBA'); hu = hu.crop(hu.getbbox()); hh = 400; hu = hu.resize((round(hu.width * hh / hu.height), hh), Image.LANCZOS); yaz(z, golge(hu, 9, 130), W - hu.width - 8, H - hh - 12); z.convert('RGB').save(f'{O}/one_cikan_{l}.png')
for l in (sys.argv[3].split(',') if len(sys.argv) > 3 else Y):
    one(l)
    for i in range(len(SAHNE)):
        if 'ipad' in sys.argv: yap(l, i, 2064, 2752, f'ipad_{l}_{i+1}.jpg'); yap(l, i, 1440, 2560, f'tab_{l}_{i+1}.jpg'); continue      # ekranlar &boyut=1032x1376 turundan
        yap(l, i, 1320, 2868, f'ios69_{l}_{i+1}.jpg'); yap(l, i, 1080, 1920, f'play_{l}_{i+1}.jpg')
Image.open(K + '../Icon/app_icon_1024.png').convert('RGB').resize((512, 512), Image.LANCZOS).save(O + '/play_ikon_512.png'); print('tamam')
