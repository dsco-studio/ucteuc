// Kullanım: window.__s='calisiyor'; urunAc({id:'com.dsco.x.y',usd:'2,99',tr:['Ad','Açıklama (en az 50 karakter)'],en:['Name','Description']}).then(r=>window.__s=r).catch(e=>window.__s='HATA '+e)
const urunAc = async function (u) {
  const sl = ms => new Promise(r => setTimeout(r, ms)), log = [];
  const vis = e => e.getClientRects().length > 0;
  const B = t => [...document.querySelectorAll('button,[role=button],[role=listbox]')].filter(b => vis(b) && b.innerText.trim().split('\n')[0].trim() === t).pop();
  const y = async (e, t) => { e.scrollIntoView({ block: 'center' }); e.focus(); e.select(); document.execCommand('insertText', false, t); await sl(400); };
  const bek = async (f, n = 40) => { for (let i = 0; i < n; i++) { const r = f(); if (r) return r; await sl(400); } throw 'bekleme ' + f; };
  const T = () => [...document.querySelectorAll('input[type=text],textarea')].filter(vis);
  const sec = re => [...document.querySelectorAll('material-select-item,[role=option],[role=menuitem]')].filter(e => vis(e) && re.test(e.innerText.trim())).pop();
  // 1) metinler (tr varsayılan + en-US)
  await bek(() => document.querySelector('input[aria-label="Ürün Kimliği"]')); await sl(500);
  if (!B('Varsayılan – Türkçe – tr-TR')) {
    B('Çevirileri yönet').click(); await sl(2000);
    const a = await bek(() => document.querySelector('input[aria-label="Dil ara"]')); a.focus(); document.execCommand('insertText', false, 'en-US'); await sl(1200);
    [...document.querySelectorAll('[role=checkbox]')].filter(e => vis(e) && (e.closest('[role=row],label,li') || e).innerText.includes('en-US')).pop().click(); await sl(600);
    B('Uygula').click(); await sl(2500);
  }
  let f = T(); await y(f[0], u.id); await y(f[2], u.tr[0]); await y(f[3], u.tr[1]);
  B('Varsayılan – Türkçe – tr-TR').click(); await sl(1000); (await bek(() => sec(/en-US/))).click(); await sl(1500);
  f = T(); await y(f[f.length - 2], u.en[0]); await y(f[f.length - 1], u.en[1]); log.push(f.map(i => i.value));
  B('İleri').click();
  // 2) satın alma seçeneği + fiyat
  const p = await bek(() => document.querySelector('input[aria-label="Satın alma seçeneği kimliği"]')); await sl(1500); await y(p, 'satin-al');
  B('Fiyatları ayarla').click(); await sl(1000); (await bek(() => sec(/toplu/))).click(); await sl(2000);
  [...document.querySelectorAll('[role=checkbox],input[type=checkbox]')].filter(e => vis(e) && /Tüm satır/.test(e.getAttribute('aria-label') || ''))[0].click(); await sl(1000);
  B('Devam Et').click(); await sl(2000);
  (await bek(() => B('TRY'))).click(); await sl(1000); (await bek(() => sec(/^USD$/))).click(); await sl(1200);
  await y(await bek(() => [...document.querySelectorAll('input')].filter(i => vis(i) && /USD için/.test(i.getAttribute('aria-label') || '')).pop()), u.usd); await sl(700);
  B('Uygula').click(); await sl(5000);
  // 3) ABD fiyatı tutuyorsa etkinleştir
  const tx = document.body.innerText;
  for (const k of ['Türkiye', 'Amerika Birleşik Devletleri', 'Almanya']) { const i = tx.indexOf('\n' + k + '\n'); log.push(tx.slice(i + 1, i + 45).split('\n').join('|')); }
  if (log.some(s => typeof s === 'string' && s.includes('Birleşik Devletleri|USD ' + u.usd))) { B('Etkinleştir').click(); await sl(6000); log.push(location.href.split('/').pop()); }
  return log;
};
