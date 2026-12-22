// Mağaza girişi düzenleme sayfası. sira: 0 simge, 1 özellik grafiği, 2 telefon. urls: [[adres, dosya adı], ...]
const gorselYukle = async function (sira, urls) {
  const sl = ms => new Promise(r => setTimeout(r, ms));
  const var_ = () => [...document.querySelectorAll('button[aria-label$="kaldır"]')].map(b => b.getAttribute('aria-label').replace(' öğesini kaldır', ''));
  const b = [...document.querySelectorAll('button')].filter(b => b.offsetParent && b.innerText.trim() === 'Öğe kitaplığını aç')[sira];
  b.scrollIntoView({ block: 'center' }); await sl(300); b.click(); await sl(2500);
  for (const [u, ad] of urls) {
    const bl = await (await fetch(u)).blob(), dt = new DataTransfer();
    dt.items.add(new File([bl], ad, { type: ad.endsWith('png') ? 'image/png' : 'image/jpeg' }));
    const inp = [...document.querySelectorAll('input[type=file]')].pop(); inp.files = dt.files; inp.dispatchEvent(new Event('change', { bubbles: true }));
    for (let n = 0; !var_().includes(ad) && n < 40; n++) await sl(500);
    await sl(600);
  }
  return var_();
};
