"""Ucte Uc magaza gorselleri (bu oyuna ozgu duzen): lacivert carsi zemini + kemerli baslik + duz, altin cerceveli telefon.
python3 tools/magaza/uu_magaza.py <ekran_turu_klasoru> <cikti_klasoru>
Ekran goruntuleri: <dil>_<ekran>.png (tools: /tmp/tur.js, 402x874 @3x = 1206x2622)."""
import sys, os
from PIL import Image, ImageDraw, ImageFont, ImageFilter, ImageEnhance
SHOT, OUT = sys.argv[1], sys.argv[2]
ROOT = os.path.dirname(os.path.abspath(__file__)) + "/../../UcteUc/Assets/UcteUc/Resources/"
ART = ROOT + "Art/"
FONT = [f for f in (ROOT + "Fonts/Rowdies-Bold.ttf", ROOT + "Fonts/Signika-SemiBold.ttf") if os.path.exists(f)]
if not FONT:
    import glob; FONT = glob.glob(ROOT + "Fonts/*.ttf")
FONT = FONT[0]
os.makedirs(OUT, exist_ok=True)
NIGHT = (27, 31, 75); CREAM = (255, 246, 227); GOLD = (242, 180, 60); GOLDD = (184, 128, 30)
SCENES = ["ana_sayfa", "oyun20", "oyun30_cuval", "kazandin", "dukkanlar", "siparis"]
TILES = [("es_cay_00", "es_nazar_00"), ("es_lokum_01", "es_cay_03"), ("es_baharat_02", "es_cini_01"), ("es_kahve_00", "es_bakir_02"), ("es_hali_00", "es_cini_04"), ("es_lokum_04", "es_bakir_00")]
CAP = {
 "tr": [("Çarşının tezgâhlarını", "topla!"), ("Aynı üç eşyayı bul,", "rafa gönder"), ("Çuvalın içinde", "ne var?"), ("Süre yok, can yok:", "keyfine bak"), ("Sekiz dükkân,", "yüzlerce bölüm"), ("Müşteri sepetlerini", "doldur")],
 "en": [("Tidy up the", "bazaar counters!"), ("Find three,", "send them to the shelf"), ("What's inside", "the sack?"), ("No timer, no lives:", "just relax"), ("Eight shops,", "hundreds of levels"), ("Fill the", "customer baskets")],
 "de": [("Räume die", "Basartheken auf!"), ("Finde drei,", "stell sie ins Regal"), ("Was steckt", "im Sack?"), ("Kein Timer, keine Leben:", "einfach entspannen"), ("Acht Läden,", "Hunderte Level"), ("Fülle die", "Kundenkörbe")],
 "az": [("Bazarın piştaxtalarını", "yığ!"), ("Eyni üç əşyanı tap,", "rəfə göndər"), ("Kisənin içində", "nə var?"), ("Vaxt yox, can yox:", "kefinə bax"), ("Səkkiz dükan,", "yüzlərlə bölmə"), ("Müştəri səbətlərini", "doldur")],
}
def cover(im, W, H):
    r = max(W / im.width, H / im.height); im = im.resize((round(im.width * r) + 1, round(im.height * r) + 1), Image.LANCZOS)
    x, y = (im.width - W) // 2, (im.height - H) // 2; return im.crop((x, y, x + W, y + H))
def text(d, s, size, maxw):
    f = ImageFont.truetype(FONT, size)
    while f.getlength(s) > maxw and size > 20: size -= 4; f = ImageFont.truetype(FONT, size)
    return f
def tile(name, size):
    k = Image.open(ART + "karo.png").convert("RGBA").resize((size, size), Image.LANCZOS)
    it = Image.open(ART + name + ".png").convert("RGBA"); s = int(size * 0.66); it = it.resize((s, s), Image.LANCZOS)
    k.alpha_composite(it, ((size - s) // 2, (size - s) // 2 - int(size * 0.03))); return k
def make(lang, i, W, H, name):
    bg = cover(Image.open(ART + "bg_home.png").convert("RGB"), W, H).filter(ImageFilter.GaussianBlur(W // 60))
    bg = Image.blend(bg, Image.new("RGB", (W, H), NIGHT), 0.62).convert("RGBA")
    d = ImageDraw.Draw(bg)
    capH = int(H * 0.215)
    # kemerli baslik bandi
    band = Image.new("RGBA", (W, capH + W // 6), (0, 0, 0, 0)); bd = ImageDraw.Draw(band)
    bd.rectangle((0, 0, W, capH - W // 14), fill=NIGHT + (255,))
    bd.pieslice((-W // 4, capH - W // 2.2, W * 5 // 4, capH + W // 9), 0, 180, fill=NIGHT + (255,))
    bg.alpha_composite(band, (0, 0))
    d = ImageDraw.Draw(bg)
    d.arc((-W // 4, capH - W // 2.2, W * 5 // 4, capH + W // 9), 8, 172, fill=GOLD, width=max(4, W // 180))
    a, b = CAP[lang][i]
    fa = text(d, a, int(W * 0.074), W * 0.80); fb = text(d, b, int(W * 0.092), W * 0.84)
    ya = int(capH * 0.20)
    d.text((W / 2, ya), a, font=fa, fill=CREAM, anchor="ma")
    d.text((W / 2, ya + fa.size * 1.18), b, font=fb, fill=GOLD, anchor="ma", stroke_width=max(2, W // 300), stroke_fill=GOLDD)
    # telefon: duz, altin cerceve, alttan tasar
    shot = Image.open(os.path.join(SHOT, f"{lang}_{SCENES[i]}.png")).convert("RGB")
    pw = int(W * 0.74); ph = int(pw * shot.height / shot.width); shot = shot.resize((pw, ph), Image.LANCZOS)
    rad = pw // 11; fr = max(8, W // 70)
    mask = Image.new("L", (pw, ph), 0); ImageDraw.Draw(mask).rounded_rectangle((0, 0, pw, ph), rad, fill=255)
    px, py = (W - pw) // 2, capH + int(W * 0.13)
    sh = Image.new("RGBA", (W, H), (0, 0, 0, 0)); ImageDraw.Draw(sh).rounded_rectangle((px - fr, py - fr + W // 50, px + pw + fr, py + ph + fr + W // 50), rad + fr, fill=(0, 0, 0, 150))
    bg.alpha_composite(sh.filter(ImageFilter.GaussianBlur(W // 40)))
    d = ImageDraw.Draw(bg)
    d.rounded_rectangle((px - fr, py - fr, px + pw + fr, py + ph + fr), rad + fr, fill=GOLD, outline=GOLDD, width=max(2, W // 400))
    bg.paste(shot, (px, py), mask)
    # iki karo: telefonun ust koselerinde, simetrik
    ts = int(W * 0.17)
    for k, nm in enumerate(TILES[i]):
        t = tile(nm, ts).rotate(-10 if k == 0 else 10, resample=Image.BICUBIC, expand=True)
        x = px - t.width // 2 + (0 if k == 0 else pw); bg.alpha_composite(t, (x, py - t.height // 2 + ts // 6))
    bg.convert("RGB").save(os.path.join(OUT, name), quality=92)
for lang in CAP:
    if not os.path.exists(os.path.join(SHOT, f"{lang}_{SCENES[0]}.png")): continue
    for i in range(len(SCENES)):
        make(lang, i, 1206, 2622, f"ios_{lang}_{i+1}.png")
        make(lang, i, 1320, 2868, f"ios69_{lang}_{i+1}.png")
        make(lang, i, 1080, 1920, f"play_{lang}_{i+1}.png")
print("tamam")
