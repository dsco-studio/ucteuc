"""Ikon sayfalarini (4x3, saydam zemin) keser -> Resources/Art/ic_<ad>.png (256x256). Eski ic_*.png dosyalarinin TAMAMINI siler.
python3 tools/art/ikon_kes.py <kaynak_klasor>   (kaynak: ikon1..4.png; bulutta /home/claude/uu_art)"""
import sys, os, glob, uuid, shutil
import numpy as np
from PIL import Image
from scipy import ndimage as ndi
HERE = os.path.dirname(os.path.abspath(__file__)); OUT = os.path.join(HERE, "../../UcteUc/Assets/UcteUc/Resources/Art")
SHEETS = {
 "ikon1": ["settings", "restart", "close", "check", "home", "play", "lock", "star", "coin", "coins", "purse", "key"],
 "ikon2": ["undo", "shuffle", "magnet", "side", "hint", "gift", "daily", "book", "map", "trophy", "stats", "shop"],
 "ikon3": ["music", "sound_on", "sound_off", "vibrate", "globe", "eye", "question", "share", "video", "adfilm", "pin", "lantern"],
 "ikon4": ["chest", "collection", "sparkle2", "coin_base", "apprentice", "slot", "crown", "flag", "flame", "bell", "medal", "hourglass"],
}
ALIAS = {"help": "question", "moves": "hourglass", "motion": "sparkle2", "hintarrow": "hint"}     # kodda gecen eski adlar
TEMPLATE_META = os.path.join(OUT, "fx_glow.png.meta")
def save(im, name):
    p = os.path.join(OUT, "ic_" + name + ".png"); im.save(p)
    if not os.path.exists(p + ".meta"):
        m = open(TEMPLATE_META).read().split("\n"); m[1] = "guid: " + uuid.uuid4().hex; open(p + ".meta", "w").write("\n".join(m))
if __name__ == "__main__":
    src = sys.argv[1]
    keep = set(n for v in SHEETS.values() for n in v) | set(ALIAS)
    for f in glob.glob(os.path.join(OUT, "ic_*.png")):
        if os.path.basename(f)[3:-4] not in keep: os.remove(f); os.path.exists(f + ".meta") and os.remove(f + ".meta")
    for sheet, names in SHEETS.items():
        a = np.array(Image.open(os.path.join(src, sheet + ".png")).convert("RGBA")); H, W = a.shape[:2]
        lab, n = ndi.label(a[..., 3] > 24)
        for i, name in enumerate(names):
            r, c = i // 4, i % 4
            ids = [k for k, sl in enumerate(ndi.find_objects(lab), 1) if (lab[sl] == k).sum() > 60 and int(((sl[0].start + sl[0].stop) / 2) // (H / 3)) == r and int(((sl[1].start + sl[1].stop) / 2) // (W / 4)) == c]
            m = np.isin(lab, ids); ys, xs = np.where(m); piece = a[ys.min():ys.max() + 1, xs.min():xs.max() + 1].copy()
            piece[..., 3] = np.where(m[ys.min():ys.max() + 1, xs.min():xs.max() + 1], piece[..., 3], 0)
            p = Image.fromarray(piece); s = 244 / max(p.size); p = p.resize((round(p.width * s), round(p.height * s)), Image.LANCZOS)
            t = Image.new("RGBA", (256, 256), (0, 0, 0, 0)); t.paste(p, ((256 - p.width) // 2, (256 - p.height) // 2)); save(t, name)
    for a_, b_ in ALIAS.items(): save(Image.open(os.path.join(OUT, "ic_" + b_ + ".png")), a_)
    print("ikonlar yazildi:", sum(len(v) for v in SHEETS.values()), "+", len(ALIAS), "takma ad")
