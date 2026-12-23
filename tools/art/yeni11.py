"""1.1 gorselleri: engeller, musteriler, tezgah zemini (AI kaynaklari /home/claude/uu_art) + cizilen raf/yuva/vitrin.
python3 tools/art/yeni11.py <kaynak_klasor>"""
import sys, os, math
import numpy as np, cairocffi as cairo
from PIL import Image, ImageFilter
from scipy import ndimage as ndi
S = sys.argv[1]; O = os.path.dirname(os.path.abspath(__file__)) + '/../../UcteUc/Assets/UcteUc/Resources/Art'
def kes(f, c, r, names, size, pad=4):
    a = np.array(Image.open(f'{S}/{f}.png').convert('RGBA')); h, w = a.shape[:2]; lab, n = ndi.label(a[..., 3] > 20); sl = ndi.find_objects(lab); cells = {}
    for k, s in enumerate(sl, 1):
        if (lab[s] == k).sum() < 30: continue
        cy = (s[0].start + s[0].stop) / 2; cx = (s[1].start + s[1].stop) / 2; cells.setdefault((min(r - 1, int(cy // (h / r))), min(c - 1, int(cx // (w / c)))), []).append(k)
    for i, nm in enumerate(names):
        if nm is None: continue
        m = np.isin(lab, cells[(i // c, i % c)]); m2 = ndi.binary_dilation(m, iterations=2); ys, xs = np.where(m); p = a.copy(); p[..., 3] = np.where(m2, p[..., 3], 0)
        p = p[max(0, ys.min() - 1):ys.max() + 2, max(0, xs.min() - 1):xs.max() + 2]
        # saydam kenarlarin rengi: komsu renk (kenar kararmasin)
        al = p[..., 3] == 0
        if al.any(): idx = ndi.distance_transform_edt(al, return_distances=False, return_indices=True); p[..., :3] = p[idx[0], idx[1], :3]
        im = Image.fromarray(p); s = (size - 2 * pad) / max(im.size); im = im.resize((round(im.width * s), round(im.height * s)), Image.LANCZOS)
        t = Image.new('RGBA', (size, size), tuple(int(v) for v in p[..., :3].reshape(-1, 3).mean(0)) + (0,)); t.paste(im, ((size - im.width) // 2, (size - im.height) // 2)); t.save(f'{O}/{nm}.png')
if __name__ == '__main__':
    kes('engel', 3, 3, ['ob_zincir', 'ob_anahtar', 'ob_ip', 'ob_cuval', 'ob_altin', 'ic_zil', 'ui_fis', 'ic_sepet', 'ui_tabela'], 320)
    kes('musteri', 3, 2, ['mus_%d' % i for i in range(6)], 400)
    if os.path.exists(f'{S}/simge.png'): kes('simge', 4, 2, ['dk_%d' % i for i in range(8)], 256)
    Image.open(f'{S}/tezgah2.png').convert('RGB').resize((1080, 1920), Image.LANCZOS).save(f'{O}/bg_tezgah.png')
    # ---- raf (9 dilim, 220x220, kenar 70) ----
    def yuvar(c, x, y, w, h, r): c.new_path(); c.arc(x + w - r, y + r, r, -math.pi / 2, 0); c.arc(x + w - r, y + h - r, r, 0, math.pi / 2); c.arc(x + r, y + h - r, r, math.pi / 2, math.pi); c.arc(x + r, y + r, r, math.pi, 1.5 * math.pi); c.close_path()
    def kaydet(s, nm):
        w, h = s.get_width(), s.get_height(); a = np.frombuffer(bytes(s.get_data()), np.uint8).reshape(h, w, 4).copy(); al = a[..., 3:4].astype(float); c = np.where(al > 0, a[..., :3] * 255.0 / np.maximum(al, 1), 0).clip(0, 255).astype(np.uint8); out = np.dstack([c[..., ::-1], a[..., 3]]); m = a[..., 3] == 0
        if m.any() and (~m).any(): idx = ndi.distance_transform_edt(m, return_distances=False, return_indices=True); out[..., :3] = out[idx[0], idx[1], :3]
        Image.fromarray(out).save(f'{O}/{nm}.png')
    hx = lambda s: tuple(int(s[i:i + 2], 16) / 255 for i in (0, 2, 4))
    def grad(y0, y1, *st):
        g = cairo.LinearGradient(0, y0, 0, y1)
        for o, r in st: g.add_color_stop_rgb(o, *hx(r))
        return g
    W = 220; s = cairo.ImageSurface(cairo.FORMAT_ARGB32, W, W); c = cairo.Context(s)
    yuvar(c, 2, 8, W - 4, W - 10, 46); c.set_source_rgba(0, 0, 0, .35); c.fill()
    yuvar(c, 2, 2, W - 4, W - 10, 46); c.set_source_rgb(*hx('2A1409')); c.fill()
    yuvar(c, 8, 8, W - 16, W - 22, 40); c.set_source(grad(8, W - 14, (0, '8A5230'), (.5, '6E3D21'), (1, '4F2A15'))); c.fill()
    yuvar(c, 15, 15, W - 30, W - 36, 34); c.set_source(grad(15, W - 20, (0, 'FFE08A'), (.5, 'E2A93B'), (1, 'A66E1C'))); c.set_line_width(5); c.stroke()
    yuvar(c, 22, 22, W - 44, W - 50, 28); c.set_source(grad(22, W - 28, (0, '4A2612'), (1, '6B3B20'))); c.fill()
    kaydet(s, 'ui_raf')
    s = cairo.ImageSurface(cairo.FORMAT_ARGB32, 160, 160); c = cairo.Context(s)
    yuvar(c, 2, 2, 156, 156, 34); c.set_source_rgb(*hx('8E5A34')); c.fill()
    yuvar(c, 2, 2, 156, 151, 34); c.set_source_rgb(*hx('2B1409')); c.fill()
    yuvar(c, 7, 9, 146, 143, 30); c.set_source(grad(9, 150, (0, '3A1D0D'), (1, '55301A'))); c.fill()
    kaydet(s, 'ui_yuva')
    # ---- vitrin cami (karo boyu 256x280 yuz alani) ----
    s = cairo.ImageSurface(cairo.FORMAT_ARGB32, 256, 256); c = cairo.Context(s)
    yuvar(c, 4, 4, 248, 248, 44); c.set_source_rgba(*hx('8FD3EE'), .40); c.fill()
    c.save(); yuvar(c, 14, 14, 228, 228, 36); c.clip()
    for x, w, a in ((40, 46, .55), (112, 18, .40)):
        c.move_to(x + 70, 0); c.line_to(x + 70 + w, 0); c.line_to(x - 60 + w, 256); c.line_to(x - 60, 256); c.close_path(); c.set_source_rgba(1, 1, 1, a); c.fill()
    c.restore()
    yuvar(c, 9, 9, 238, 238, 40); c.set_source_rgb(*hx('3B1D0C')); c.set_line_width(18); c.stroke()
    yuvar(c, 9, 9, 238, 238, 40); c.set_source(grad(9, 247, (0, 'FFE39A'), (.5, 'E0A436'), (1, 'A56B1A'))); c.set_line_width(10); c.stroke()
    for x, y in ((26, 26), (230, 26), (26, 230), (230, 230)): c.arc(x, y, 10, 0, 7); c.set_source_rgb(*hx('3B1D0C')); c.fill(); c.arc(x, y - 1, 7, 0, 7); c.set_source_rgb(*hx('FFE39A')); c.fill()
    kaydet(s, 'ob_vitrin')
