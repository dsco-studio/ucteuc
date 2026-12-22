// Play Console → one-time-products/create. Varsayılan dil en-US; diğer altı dil çeviri olarak eklenir. urun = {id, usd, dil:{'en-US':[ad,açıklama],...}}
const urunAc7 = async function (id, u) {
  const sl = ms => new Promise(r => setTimeout(r, ms)), log = [], D = ['tr-TR', 'de-DE', 'es-ES', 'fr-FR', 'pt-BR', 'it-IT'];
  const vis = e => e.getClientRects().length > 0, S = x => window.__s = x;
  const B = t => [...document.querySelectorAll('button,[role=button],[role=listbox]')].filter(b => vis(b) && b.innerText.trim().split('\n')[0].trim() === t).pop();
  const y = async (e, t) => { e.scrollIntoView({ block: 'center' }); e.focus(); e.select(); document.execCommand('insertText', false, t); await sl(350); };
  const bek = async (f, n = 40) => { for (let i = 0; i < n; i++) { const r = f(); if (r) return r; await sl(400); } throw 'bekleme ' + f; };
  const T = () => [...document.querySelectorAll('input[type=text],textarea')].filter(vis);
  const sec = re => [...document.querySelectorAll('material-select-item,[role=option],[role=menuitem]')].filter(e => vis(e) && re.test(e.innerText.trim())).pop();
  const dilB = () => [...document.querySelectorAll('button,[role=button],[role=listbox]')].filter(b => vis(b) && (b.innerText.match(/– [a-z]{2}-[A-Z]{2}/g) || []).length === 1 && /arrow_drop_down/.test(b.innerText)).pop();
  await bek(() => document.querySelector('input[aria-label="Ürün Kimliği"]')); await sl(500);
  if (!dilB()) {
    B('Çevirileri yönet').click(); await sl(2000);
    const a = await bek(() => document.querySelector('input[aria-label="Dil ara"]'));
    for (const l of D) {
      a.focus(); a.select(); document.execCommand('insertText', false, l); await sl(900);
      const c = [...document.querySelectorAll('[role=checkbox]')].filter(e => vis(e) && (e.closest('[role=row],label,li') || e).innerText.includes(l)).pop(); if (!c) throw 'dil yok ' + l;
      if (c.getAttribute('aria-checked') !== 'true') c.click(); await sl(400);
    }
    B('Uygula').click(); await sl(2500);
  }
  S('metin'); let f = T(); await y(f[0], id); await y(f[f.length - 2], u['en-US'][0]); await y(f[f.length - 1], u['en-US'][1]);
  for (const l of D) {
    for (let k = 0; k < 4 && !dilB().innerText.includes(l); k++) { if (!sec(new RegExp(l))) dilB().click(); await sl(900); const o = sec(new RegExp(l)); if (o) o.click(); await sl(1000); }
    if (!dilB().innerText.includes(l)) throw 'gecis ' + l;
    f = T(); await y(f[f.length - 2], u[l][0]); await y(f[f.length - 1], u[l][1]);
    f = T(); if (f[f.length - 2].value !== u[l][0] || f[f.length - 1].value !== u[l][1]) throw 'metin ' + l; log.push(l);
  }
  if (T()[0].value !== id) throw 'kimlik';
  S('fiyat'); await sl(500); B('İleri').click();
  const p = await bek(() => document.querySelector('input[aria-label="Satın alma seçeneği kimliği"]')); await sl(1500); await y(p, 'satin-al');
  B('Fiyatları ayarla').click(); await sl(1000); (await bek(() => sec(/toplu/))).click(); await sl(2000);
  const hep = () => [...document.querySelectorAll('[role=checkbox]')].filter(e => vis(e) && /Tüm satır/.test(e.getAttribute('aria-label') || '')).pop();
  (await bek(hep)).scrollIntoView({ block: 'center' }); S('SEC'); // burada kutuya ekrandan gerçek tıklama gerekir
  for (let k = 0; k < 400 && hep().getAttribute('aria-checked') !== 'true'; k++) await sl(400);
  B('Devam Et').click(); await sl(2000);
  (await bek(() => B('TRY'))).click(); await sl(1000); (await bek(() => sec(/^USD$/))).click(); await sl(1200);
  await y(await bek(() => [...document.querySelectorAll('input')].filter(i => vis(i) && /USD için/.test(i.getAttribute('aria-label') || '')).pop()), u.usd); await sl(700);
  B('Uygula').click(); await sl(5000);
  const tx = document.body.innerText;
  for (const k of ['Türkiye', 'Amerika Birleşik Devletleri', 'Almanya']) { const i = tx.indexOf('\n' + k + '\n'); log.push(tx.slice(i + 1, i + 45).split('\n').join('|')); }
  if (log.some(s => s.includes('Birleşik Devletleri|USD ' + u.usd))) { B('Etkinleştir').click(); await sl(6000); log.push(location.href.split('/').pop()); }
  return log;
};
