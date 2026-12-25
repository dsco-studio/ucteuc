# -*- coding: utf-8 -*-
"""Ustten akan parlak bal (2.0 magaza gorsellerinin bu oyuna ozgu basligi). Damlalar yumusak birlesir, isik kabartmadan hesaplanir; resim ya da kredi kullanilmaz."""
import math, random
import numpy as np, cv2
def _smin(a, b, k): h = np.clip(.5 + .5 * (b - a) / k, 0, 1); return b * (1 - h) + a * h - k * h * (1 - h)
def damlalar(W, tohum, yasak=()):
    """(x, yaricap, uzunluk) listesi; yasak: (x0,x1) oranlari, o aralikta damla kisa kalir"""
    r = random.Random(tohum); L = []; x = .012; k = r.randrange(3)
    while x < 1.03:
        k += 1; g = r.uniform(.058, .078) if k % 3 == 0 else r.uniform(.036, .052); u = r.uniform(.115, .165) if k % 3 == 0 else r.uniform(.055, .090) if k % 3 == 1 else r.uniform(.022, .040)
        if any(a < x < b for a, b in yasak): u = min(u, .036)
        L.append((x, g * .5, u)); x += g + r.uniform(.040, .070)
    return L
def dizi(tohum, uzun=((.297, .029, .118), (.728, .025, .080))):
    """HUD'a gore damla dizisi: uzun damlalar yalniz bal sayaci ile bolum levhasinin arasina ve levhanin sagina iner; digerleri kisa"""
    r = random.Random(tohum); L = [(x + r.uniform(-.004, .004), g * r.uniform(.94, 1.06), u * r.uniform(.86, 1.14)) for x, g, u in uzun]
    for x, g, u in ((.012, .024, .060), (.088, .027, .040), (.165, .019, .024), (.232, .022, .046), (.372, .018, .026), (.445, .024, .034), (.522, .017, .020), (.596, .023, .036), (.664, .017, .022), (.800, .020, .030), (.872, .026, .050), (.945, .021, .034), (1.005, .024, .066)): L.append((x + r.uniform(-.008, .008), g * r.uniform(.92, 1.10), u * r.uniform(.70, 1.30)))
    return sorted(L)
def bal(W, h, tohum=1, yasak=(), L=None, petek=True):
    """W genislik, h balin duz kenari (px). Donen: RGBA uint8 (yukseklik h + pay), golge maskesi"""
    q = 2 if W < 1500 else 1.5; w = int(W / 1); H = int(h + W * .24); y, x = np.mgrid[0:H, 0:w].astype(np.float32); kenar = h + W * .012 * np.sin(x / W * 9 + tohum) + W * .006 * np.sin(x / W * 23 + tohum * 2)
    d = y - kenar                                   # asagisi arti
    for (cx, r, u) in (L or damlalar(W, tohum, yasak)):
        cx, r, u = cx * W, r * W, u * W; y1 = h + u; yy = np.clip(y, h - W * .05, y1); t_ = np.clip((y - h) / max(1, u), 0, 1); yar = r * (.80 + .20 * t_ * t_ * (3 - 2 * t_) if u > W * .05 else 1); k = np.sqrt((x - cx) ** 2 + (y - yy) ** 2) - yar; d = _smin(d, k, W * .030)
    ic = np.clip(-d, 0, None); alfa = np.clip(.5 - d, 0, 1)
    R = W * .034; t = np.clip(ic / R, 0, 1); z = np.sqrt(np.clip(1 - (1 - t) ** 2, 0, 1)) * R * .82; z = cv2.GaussianBlur(z, (0, 0), W / 210)            # yuvarlak kenarli kabartma
    cz = 0
    if petek:                                       # balin icinden gorunen petek: cok hafif cukur cizgi
        a = W * .062; s3 = math.sqrt(3); px, py = x, y + a * .3; q1 = (s3 / 3 * px - py / 3) / a; r1 = (2 / 3 * py) / a; s1 = -q1 - r1; rq, rr, rs = np.round(q1), np.round(r1), np.round(s1); dq, dr, ds = abs(rq - q1), abs(rr - r1), abs(rs - s1); m = (dq > dr) & (dq > ds); rq = np.where(m, -rr - rs, rq); m2 = (~m) & (dr > ds); rr = np.where(m2, -rq - rs, rr); cxh, cyh = a * s3 * (rq + rr / 2), a * 1.5 * rr; ux, uy = abs(px - cxh), abs(py - cyh); hx = np.maximum(ux, ux * .5 + uy * s3 / 2) / (a * s3 / 2); cz = np.clip((hx - .84) / .15, 0, 1); cz = cz * cz * (3 - 2 * cz) * np.clip((h * .99 - y) / (W * .05), 0, 1)
        z = z - cv2.GaussianBlur(cz.astype(np.float32), (0, 0), W / 400) * W * .0030
    gx = cv2.Sobel(z, cv2.CV_32F, 1, 0, ksize=3) / 8; gy = cv2.Sobel(z, cv2.CV_32F, 0, 1, ksize=3) / 8; n = np.dstack([-gx, -gy, np.full_like(z, .62)]); n /= np.linalg.norm(n, axis=2, keepdims=True)
    v = np.clip(y / h, 0, 1.7)[..., None]; ust, orta, alt = (np.array(c, np.float32) for c in ((255, 214, 84), (255, 190, 42), (252, 166, 22))); ren = np.where(v < .8, ust + (orta - ust) * (v / .8), orta + (alt - orta) * np.clip((v - .8) / .5, 0, 1))
    isik = np.array([-.40, -.62, .68], np.float32); isik /= np.linalg.norm(isik); yay = np.clip((n * isik).sum(2), 0, 1); derin = np.clip(ic / (W * .026), 0, 1)[..., None]
    ren = ren * (.80 + .30 * yay[..., None]); ren = ren * (.70 + .30 * derin) + np.array((214, 104, 4), np.float32) * (.30 * (1 - derin))          # ince kenar: koyu amber
    icis = np.clip((n[..., 1] * .75 + n[..., 0] * .45 - .10) / .7, 0, 1)[..., None] * np.clip(ic / (W * .006), 0, 1)[..., None]; ren += np.array((58, 60, 26), np.float32) * icis                # isigin girdigi yuzun karsisi parlar (saydam bal)
    hv = isik + np.array([0, 0, 1], np.float32); hv /= np.linalg.norm(hv); sp = np.clip((n * hv).sum(2), 0, 1); kap = np.clip((y - h * .80) / (W * .06), 0, 1); par = (np.clip((sp - .986) / .010, 0, 1) ** 1.4 * 205 + sp ** 26 * 30) * kap; par = cv2.GaussianBlur(par, (0, 0), W / 900); ren += par[..., None] * np.array((1, .98, .90), np.float32)
    ren += (np.asarray(cz, np.float32)[..., None] if petek else 0) * np.array((20, 26, 26), np.float32)
    pr = np.zeros((H, w), np.float32)                # damlalarin parlak yansimalari: sol ustte uzun, ucunda yuvarlak
    for (cx, r, u) in (L or damlalar(W, tohum, yasak)):
        if u < .05: continue
        X, r_, y1 = cx * W, r * W, h + u * W; bx = X - r_ * .42; y0 = h + min(u * .30, .035) * W; yb = y1 - r_ * .55; k = max(2, int(r_ * .20)); cv2.line(pr, (int(bx + r_ * .06), int(y0)), (int(bx - r_ * .06), int(y0 + (yb - y0) * .62)), .80, k, cv2.LINE_AA); cv2.ellipse(pr, (int(bx + r_ * .02), int(yb + r_ * .10)), (int(max(2, r_ * .17)), int(max(2, r_ * .13))), 0, 0, 360, .95, -1, cv2.LINE_AA)
    pr = cv2.GaussianBlur(pr, (0, 0), W / 420)[..., None]; ren = ren * (1 - pr * .78) + np.array((255, 252, 236), np.float32) * (pr * .78)
    im = np.dstack([np.clip(ren, 0, 255), alfa * 255]).astype(np.uint8); return im
def golge(im, W, kay=.012, bul=.014, kuvvet=.55, renk=(60, 30, 4)):
    a = im[..., 3].astype(np.float32); p = int(W * .05); b = cv2.copyMakeBorder(a, 0, p, 0, 0, cv2.BORDER_CONSTANT); b = np.roll(b, int(W * kay), 0); b[:int(W * kay)] = 255; b = cv2.GaussianBlur(b, (0, 0), W * bul) * kuvvet; o = np.zeros(b.shape + (4,), np.uint8); o[..., :3] = renk; o[..., 3] = b.astype(np.uint8); return o
if __name__ == '__main__':
    import sys, time; t = time.time(); W = 1290; im = bal(W, int(W * .30), int(sys.argv[1]) if len(sys.argv) > 1 else 3); z = np.full((im.shape[0] + 60, W, 3), (150, 196, 110), np.uint8); g = golge(im, W); 
    for k in (g, im): h = min(k.shape[0], z.shape[0]); a = k[:h, :, 3:].astype(np.float32) / 255; z[:h] = (z[:h] * (1 - a) + k[:h, :, :3] * a).astype(np.uint8)
    cv2.imwrite('/tmp/_bal.jpg', z[..., ::-1], [1, 90]); print(round(time.time() - t, 1), 'sn', z.shape)
