// Ucte Uc oynanabilir reklam denemesi: once yanlis karo (geri donmeli), sonra ipucuyla sonuna kadar oynar.
const { chromium } = require('playwright');
(async () => {
  const [file, out, w, h] = process.argv.slice(2);
  const b = await chromium.launch({ executablePath: '/usr/bin/google-chrome', args:['--no-sandbox','--autoplay-policy=no-user-gesture-required'] });
  const p = await b.newPage({ viewport: { width: +w, height: +h }, deviceScaleFactor: 1.5 });
  const errs = []; p.on('pageerror', e => errs.push(e.message)); p.on('console', m => { if (m.type()==='error') errs.push(m.text()); });
  await p.goto('file://' + file); await p.waitForTimeout(1500); await p.screenshot({ path: out + '_0.png' }); const t0=Date.now();
  const D=()=>p.evaluate(()=>{const t=__t();const e=t.ipucu();return {mesgul:t.mesgul,durum:t.durum,S:t.S,OX:t.OX,OY:t.OY,e:e&&[e.x,e.y,e.k,Math.abs(e.x-e.tx)+Math.abs(e.y-e.ty)],kalan:t.karo.filter(a=>a.d===0).length,y:t.karo.filter(a=>a.d===0&&a.k===3).map(a=>[a.x,a.y])}});
  let d=await D(); if(d.y.length&&d.kalan===5){await p.mouse.click(d.OX+d.y[0][0]*d.S,d.OY+d.y[0][1]*d.S); await p.waitForTimeout(350); await p.screenshot({path:out+'_yanlis.png'}); await p.waitForTimeout(900); await p.screenshot({path:out+'_geri.png'});}
  let n=1,tik=0;
  for(let i=0;i<400;i++){ d=await D(); if(d.durum==='son') break; if(d.mesgul||!d.e||d.e[3]>6){await p.waitForTimeout(90);continue}
    await p.mouse.click(d.OX+d.e[0]*d.S,d.OY+d.e[1]*d.S); tik++; await p.waitForTimeout(330); if([1,2,3,5,12,18].includes(tik)) await p.screenshot({path:`${out}_t${tik}.png`}); }
  const s=((Date.now()-t0)/1000).toFixed(1); await p.waitForTimeout(1300); await p.screenshot({ path: out + '_son.png' }); d=await D(); console.log(JSON.stringify({dokunus:tik,sure:s,kalan:d.kalan,durum:d.durum,errs})); await b.close();
})();
