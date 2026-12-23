"""Esya sayfalarini (4x3 izgara, saydam zemin, 12 esya) tek tek karelere keser -> Resources/Art/es_<dukkan>_<nn>.png (256x256).
Kullanim: python3 tools/art/esya_kes.py <kaynak_klasor> [dukkan ...]   (kaynak: <dukkan>.png; bulutta /home/claude/uu_art)
Her esya izgara hucresine agirlik merkeziyle atanir; ayni hucredeki parcalar (zar cifti gibi) birlestirilir.
Sonda kontrol icin <kaynak>/kontrol_<dukkan>.png yazar: 12 hucrenin hepsi dolu ve tek esya mi, GOZLE bak."""
import sys, os, uuid
import numpy as np
from PIL import Image
from scipy import ndimage as ndi

SHOPS = ["cay", "lokum", "nazar", "bakir", "baharat", "cini", "kahve", "hali", "kuyum", "saat", "sahaf", "cicek", "firin", "antika", "oyuncak", "kervan"]
HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.join(HERE, "../../UcteUc/Assets/UcteUc/Resources/Art")
META = os.path.join(OUT, "fx_glow.png.meta")
COLS, ROWS, SIZE, FILL = 4, 3, 256, 236

def cut(src_dir, shop):
    im = Image.open(os.path.join(src_dir, shop + ".png")).convert("RGBA")
    a = np.array(im); alpha = a[..., 3]
    W, H = im.size; cw, ch = W / COLS, H / ROWS
    lab, n = ndi.label(alpha > 24)
    cells = {}
    for k, sl in enumerate(ndi.find_objects(lab), 1):
        area = int((lab[sl] == k).sum())
        if area < 60: continue                                  # toz
        cy, cx = ndi.center_of_mass(lab == k)
        cells.setdefault((min(ROWS - 1, int(cy // ch)), min(COLS - 1, int(cx // cw))), []).append((k, sl, area))
    sheet = Image.new("RGBA", (COLS * SIZE, ROWS * SIZE), (255, 248, 232, 255)); ok = True
    for r in range(ROWS):
        for c in range(COLS):
            parts = cells.get((r, c), [])
            idx = r * COLS + c
            if not parts: print("  BOS HUCRE:", shop, idx); ok = False; continue
            y0 = min(p[1][0].start for p in parts); y1 = max(p[1][0].stop for p in parts)
            x0 = min(p[1][1].start for p in parts); x1 = max(p[1][1].stop for p in parts)
            mask = np.isin(lab[y0:y1, x0:x1], [p[0] for p in parts])
            piece = a[y0:y1, x0:x1].copy(); piece[..., 3] = np.where(mask, piece[..., 3], 0)
            pim = Image.fromarray(piece)
            s = FILL / max(pim.size); pim = pim.resize((max(1, round(pim.width * s)), max(1, round(pim.height * s))), Image.LANCZOS)
            tile = Image.new("RGBA", (SIZE, SIZE), (0, 0, 0, 0)); tile.paste(pim, ((SIZE - pim.width) // 2, (SIZE - pim.height) // 2))
            name = "es_%s_%02d.png" % (shop, idx); path = os.path.join(OUT, name)
            tile.save(path)
            if not os.path.exists(path + ".meta"):
                m = open(META).read().split("\n"); m[1] = "guid: " + uuid.uuid4().hex
                open(path + ".meta", "w").write("\n".join(m))
            sheet.alpha_composite(tile, (c * SIZE, r * SIZE))
            if len(parts) > 3 or (x1 - x0) > cw * 1.05 or (y1 - y0) > ch * 1.05: print("  KONTROL ET:", shop, idx, len(parts), "parca", x1 - x0, y1 - y0)
    sheet.convert("RGB").resize((COLS * 128, ROWS * 128), Image.LANCZOS).save(os.path.join(src_dir, "kontrol_%s.png" % shop))
    print(shop, "tamam" if ok else "EKSIK")

if __name__ == "__main__":
    src = sys.argv[1]
    for s in (sys.argv[2:] or SHOPS): cut(src, s)
