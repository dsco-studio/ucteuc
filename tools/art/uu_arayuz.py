"""Ucte Uc arayuz takimi (21 Ara 2026): tamami kodla cizilir, kredi harcamaz. Baska oyunlardan gorsel ALINMAZ.
Dil: lacivert + altin cift cizgi + krem (Osmanli cerceve), nar kirmizisi ve zumrut vurgular. Dikis/halat/kopuk YOK.
Beyaz sekiller kodda renklendirilir (ui_round, ui_btn, ui_card...); renkli parcalar (panel, serit, plaka, dugum) hazir renklidir.
python3 tools/art/uu_arayuz.py"""
import os, math
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

ART = os.path.join(os.path.dirname(os.path.abspath(__file__)), "../../UcteUc/Assets/UcteUc/Resources/Art")
S = 4
INDIGO, INDIGO2, GOLD, GOLD2, CREAM, RED, RED2, GREEN, GREEN2 = (30, 36, 89), (48, 56, 128), (236, 180, 60), (184, 128, 30), (255, 246, 227), (200, 56, 62), (150, 38, 50), (46, 160, 104), (30, 118, 76)

def new(w, h): return Image.new("RGBA", (w * S, h * S), (0, 0, 0, 0))
def fin(im, name): im.resize((im.width // S, im.height // S), Image.LANCZOS).save(os.path.join(ART, name + ".png"))
def rr(d, box, r, **k): d.rounded_rectangle([v * S for v in box], r * S, **{a: (b * S if a == "width" else b) for a, b in k.items()})
def vgrad(im, top, bot):
    """im'in alfasini koruyarak dikey renk gecisi uygular"""
    a = np.array(im).astype(float); h = a.shape[0]
    t = np.linspace(0, 1, h)[:, None, None]
    col = np.array(top, float)[None, None, :] * (1 - t) + np.array(bot, float)[None, None, :] * t
    a[..., :3] = col; return Image.fromarray(a.astype("uint8"))
def gloss(im, box, r, alpha=90):
    g = new(im.width // S, im.height // S); rr(ImageDraw.Draw(g), box, r, fill=(255, 255, 255, alpha))
    g = g.filter(ImageFilter.GaussianBlur(3 * S))
    m = np.array(g); m[..., 3] = (m[..., 3].astype(float) * (np.array(im)[..., 3] / 255.0)).astype("uint8")
    return Image.alpha_composite(im, Image.fromarray(m))
def diamond(d, cx, cy, r, fill): d.polygon([(cx * S, (cy - r) * S), ((cx + r) * S, cy * S), (cx * S, (cy + r) * S), ((cx - r) * S, cy * S)], fill=fill)

# ---------- beyaz temel sekiller ----------
def white_round():
    im = new(128, 128); rr(ImageDraw.Draw(im), (2, 2, 126, 126), 34, fill=(255, 255, 255, 255))
    fin(vgrad(im, (255, 255, 255), (232, 232, 236)), "ui_round")
def white_btn():
    im = new(256, 128); d = ImageDraw.Draw(im)
    rr(d, (2, 2, 254, 126), 46, fill=(206, 206, 214, 255)); rr(d, (2, 2, 254, 112), 46, fill=(255, 255, 255, 255))
    rr(d, (12, 10, 244, 104), 38, outline=(236, 236, 240, 255), width=3)
    fin(gloss(im, (22, 10, 234, 46), 20, 0), "ui_btn")
    im = new(256, 256); d = ImageDraw.Draw(im)
    d.ellipse([4 * S, 4 * S, 252 * S, 252 * S], fill=(206, 206, 214, 255)); d.ellipse([4 * S, 4 * S, 252 * S, 236 * S], fill=(255, 255, 255, 255))
    d.ellipse([20 * S, 18 * S, 236 * S, 222 * S], outline=(236, 236, 240, 255), width=3 * S)
    fin(im, "ui_btn_circle")
def white_cards():
    for n in ("ui_card", "ui_card2"):
        im = new(256, 256); d = ImageDraw.Draw(im); rr(d, (2, 2, 254, 254), 40, fill=(255, 255, 255, 255))
        rr(d, (13, 13, 243, 243), 30, outline=(232, 232, 236, 255), width=2); fin(im, n)
    for n in ("ui_card_border", "ui_card_border2"):
        im = new(256, 256); d = ImageDraw.Draw(im); rr(d, (2, 2, 254, 254), 40, outline=(255, 255, 255, 255), width=8)
        rr(d, (15, 15, 241, 241), 28, outline=(255, 255, 255, 190), width=2); fin(im, n)
    im = new(256, 256); ImageDraw.Draw(im).ellipse([2 * S, 2 * S, 254 * S, 254 * S], fill=(255, 255, 255, 255)); fin(vgrad(im, (255, 255, 255), (236, 236, 240)), "ui_circle")
    im = new(256, 256); d = ImageDraw.Draw(im); d.ellipse([3 * S, 3 * S, 253 * S, 253 * S], outline=(255, 255, 255, 255), width=14 * S)
    d.ellipse([24 * S, 24 * S, 232 * S, 232 * S], outline=(255, 255, 255, 180), width=2 * S); fin(im, "ui_ring")
    im = new(128, 128); ImageDraw.Draw(im).ellipse([1 * S, 1 * S, 127 * S, 127 * S], fill=(255, 255, 255, 255)); fin(im, "ui_pill")
    im = new(256, 128); d = ImageDraw.Draw(im); rr(d, (2, 2, 254, 126), 62, outline=(255, 255, 255, 255), width=7)
    rr(d, (13, 13, 243, 115), 51, outline=(255, 255, 255, 170), width=2); fin(im, "ui_pill_border")
    im = Image.new("RGBA", (160, 160), (0, 0, 0, 0)); ImageDraw.Draw(im).rounded_rectangle((38, 38, 122, 122), 30, fill=(0, 0, 0, 255)); im.filter(ImageFilter.GaussianBlur(17)).save(os.path.join(ART, "ui_shadow.png"))
    Image.new("RGBA", (8, 8), (255, 255, 255, 255)).save(os.path.join(ART, "px.png"))

# ---------- renkli parcalar ----------
def panel():
    w, h = 448, 541; im = new(w, h); d = ImageDraw.Draw(im)
    rr(d, (2, 2, w - 2, h - 2), 38, fill=INDIGO + (255,)); rr(d, (11, 11, w - 11, h - 11), 30, fill=GOLD + (255,))
    rr(d, (16, 16, w - 16, h - 16), 26, fill=CREAM + (255,)); rr(d, (24, 24, w - 24, h - 24), 20, outline=(226, 204, 160, 255), width=2)
    for cx, cy in ((36, 36), (w - 36, 36), (36, h - 36), (w - 36, h - 36)): diamond(d, cx, cy, 7, RED + (255,)); diamond(d, cx, cy, 3, GOLD + (255,))
    fin(im, "ui_panel")
def plaque():
    w, h = 568, 219; im = new(w, h); d = ImageDraw.Draw(im)
    rr(d, (4, 12, w - 4, h - 4), 60, fill=(18, 22, 60, 255)); base = new(w, h); rr(ImageDraw.Draw(base), (4, 4, w - 4, h - 16), 60, fill=(255, 255, 255, 255))
    im = Image.alpha_composite(im, vgrad(base, INDIGO2, INDIGO)); d = ImageDraw.Draw(im)
    rr(d, (16, 16, w - 16, h - 28), 48, outline=GOLD + (255,), width=5); rr(d, (27, 27, w - 27, h - 39), 38, outline=GOLD2 + (255,), width=2)
    for cx in (46, w - 46): diamond(d, cx, (h - 12) / 2, 9, GOLD + (255,)); diamond(d, cx, (h - 12) / 2, 4, RED + (255,))
    fin(im, "ui_plaque")
def ribbon(name, c1, c2, w, h):
    im = new(w, h); d = ImageDraw.Draw(im); P = lambda pts: [(x * S, y * S) for x, y in pts]
    mid = h * 0.46; t = h * 0.30
    for sx in (1, -1):                                             # kuyruklar (arkada, koyu)
        X = lambda v: (w / 2 + sx * (v - w / 2))
        d.polygon(P([(X(6), mid - t + 26), (X(120), mid - t + 26), (X(120), mid + t + 26), (X(6), mid + t + 26), (X(50), mid + 26)]), fill=c2 + (255,))
        d.polygon(P([(X(92), mid + t), (X(120), mid + t + 26), (X(120), mid + t)]), fill=tuple(int(v * 0.6) for v in c2) + (255,))
    body = new(w, h); rr(ImageDraw.Draw(body), (92, mid - t, w - 92, mid + t), 16, fill=(255, 255, 255, 255))
    im = Image.alpha_composite(im, vgrad(body, tuple(min(255, int(v * 1.18)) for v in c1), c1)); d = ImageDraw.Draw(im)
    d.line(P([(104, mid - t + 12), (w - 104, mid - t + 12)]), fill=GOLD + (255,), width=4 * S); d.line(P([(104, mid + t - 12), (w - 104, mid + t - 12)]), fill=GOLD + (255,), width=4 * S)
    for cx in (124, w - 124): diamond(d, cx, mid, 8, GOLD + (255,))
    fin(im, name)
def divider(name, w, h):
    im = new(w, h); d = ImageDraw.Draw(im); cy = h / 2
    d.line([(20 * S, cy * S), ((w / 2 - 26) * S, cy * S)], fill=GOLD + (255,), width=3 * S); d.line([((w / 2 + 26) * S, cy * S), ((w - 20) * S, cy * S)], fill=GOLD + (255,), width=3 * S)
    diamond(d, w / 2, cy, 12, GOLD + (255,)); diamond(d, w / 2, cy, 5, INDIGO + (255,))
    for cx in (w / 2 - 40, w / 2 + 40, 14, w - 14): diamond(d, cx, cy, 5, RED + (255,))
    fin(im, name)
def portrait_ring():
    n = 330; im = new(n, n); d = ImageDraw.Draw(im); c = n / 2
    for r, col, wd in ((162, INDIGO, 8), (155, GOLD, 16), (140, GOLD2, 3), (137, INDIGO, 5)):
        d.ellipse([(c - r) * S, (c - r) * S, (c + r) * S, (c + r) * S], outline=col + (255,), width=wd * S)
    for k in range(8):
        a = k * math.pi / 4; diamond(d, c + math.cos(a) * 148, c + math.sin(a) * 148, 6, (RED if k % 2 == 0 else INDIGO) + (255,))
    fin(im, "portrait_ring")
def node(name, c1, c2, lock=False):
    n = 312; im = new(n, n); d = ImageDraw.Draw(im); c = n / 2
    d.ellipse([(c - 150) * S, (c - 138) * S, (c + 150) * S, (c + 152) * S], fill=(16, 18, 52, 110))
    d.ellipse([(c - 146) * S, (c - 146) * S, (c + 146) * S, (c + 146) * S], fill=INDIGO + (255,)); d.ellipse([(c - 134) * S, (c - 134) * S, (c + 134) * S, (c + 134) * S], fill=GOLD + (255,))
    d.ellipse([(c - 118) * S, (c - 118) * S, (c + 118) * S, (c + 118) * S], fill=GOLD2 + (255,))
    dome = new(n, n); ImageDraw.Draw(dome).ellipse([(c - 112) * S, (c - 112) * S, (c + 112) * S, (c + 112) * S], fill=(255, 255, 255, 255))
    im = Image.alpha_composite(im, vgrad(dome, c1, c2)); im = gloss(im, (c - 70, c - 96, c + 70, c - 30), 34, 120); d = ImageDraw.Draw(im)
    if lock:
        d.arc([(c - 30) * S, (c - 58) * S, (c + 30) * S, (c + 8) * S], 180, 360, fill=(70, 72, 92, 255), width=13 * S)
        rr(d, (c - 44, c - 24, c + 44, c + 48), 12, fill=(70, 72, 92, 255)); d.ellipse([(c - 9) * S, (c + 2) * S, (c + 9) * S, (c + 20) * S], fill=(200, 202, 214, 255))
    fin(im, name)
def fx():
    def radial(n, power, name, w=None, h=None):
        w = w or n; h = h or n; y, x = np.mgrid[0:h, 0:w]; r = np.sqrt(((x - w / 2) / (w / 2)) ** 2 + ((y - h / 2) / (h / 2)) ** 2)
        a = np.clip(1 - r, 0, 1) ** power; im = np.zeros((h, w, 4), "uint8"); im[..., :3] = 255; im[..., 3] = (a * 255).astype("uint8"); Image.fromarray(im).save(os.path.join(ART, name + ".png"))
    radial(512, 2.0, "fx_glow"); radial(128, 1.4, "fx_soft"); radial(384, 2.6, "fx_lamp"); radial(0, 1.6, "fx_steam", 256, 128); radial(0, 1.8, "fx_wisp", 160, 480)
    n = 128; y, x = np.mgrid[0:n, 0:n]; dx = np.abs(x - n / 2) / (n / 2); dy = np.abs(y - n / 2) / (n / 2)
    a = np.clip(1 - (dx ** 0.5 + dy ** 0.5) ** 2, 0, 1) ** 0.9; im = np.zeros((n, n, 4), "uint8"); im[..., :3] = 255; im[..., 3] = (a * 255).astype("uint8"); Image.fromarray(im).save(os.path.join(ART, "fx_sparkle.png"))
    n = 512; y, x = np.mgrid[0:n, 0:n]; ang = np.arctan2(y - n / 2, x - n / 2); r = np.hypot(x - n / 2, y - n / 2) / (n / 2)
    a = np.clip(np.cos(ang * 12) * 1.6, 0, 1) * np.clip(1 - r, 0, 1) ** 1.2 * np.clip(r * 6, 0, 1); im = np.zeros((n, n, 4), "uint8"); im[..., :3] = 255; im[..., 3] = (a * 200).astype("uint8"); Image.fromarray(im).save(os.path.join(ART, "fx_rays.png"))

if __name__ == "__main__":
    white_round(); white_btn(); white_cards(); panel(); plaque()
    ribbon("ui_ribbon_red", RED, RED2, 768, 220); ribbon("ui_ribbon_green", GREEN, GREEN2, 768, 208)
    divider("ui_divider", 648, 82); divider("home_divider", 760, 60); portrait_ring()
    node("node_cream", (255, 248, 230), (232, 212, 170)); node("node_gold", (255, 214, 92), (226, 150, 30)); node("node_green", (92, 204, 140), GREEN2)
    node("node_red", (236, 96, 96), RED2); node("node_vhard", (150, 100, 214), (86, 50, 150)); node("node_locked", (176, 178, 194), (120, 122, 142), True)
    fx(); print("arayuz takimi yazildi")

# NOT: ui_kemer.png (pencere taci) 21 Ara 2026'da ayri bir betikle cizildi; yeniden uretmek gerekirse PROJE_DURUMU 14:40 kaydina bak.
