using System;
using System.Collections.Generic;
using UnityEngine;

namespace UcteUc
{
    // WebGL sinama kancasi: yalniz adreste ?test=1 varken kurulur. Disaridaki betik SendMessage("Sinama", "Komut", "bolum 24") ile
    // istedigi ekrani acar, oyunu kendi kendine oynatir (tools/ci/kare.js). Oyuncu surumunde hic calismaz.
    public class UUTest : MonoBehaviour
    {
        public static void Kur() { if (!(Application.absoluteURL ?? "").Contains("test=1")) return; new GameObject("Sinama").AddComponent<UUTest>(); }

        public void Komut(string k)
        {
            var p = k.Split(' '); int n = p.Length > 1 && int.TryParse(p[1], out int q) ? q : 0; var a = UUApp.I; string s = p.Length > 1 ? p[1] : "";
            try
            {
                switch (p[0])
                {
                    case "temiz": UUSave.tutorialDone = 0x7FFFFFFF; Kapat(); break;
                    case "kapat": Kapat(); break;
                    case "vitrinkur": UUDebugTour.Showcase(); UUSave.level = 212; UUSave.bStartWater = 2; UUSave.bStartWide = 1; a.RefreshHome(); if (UUDunya.I != null) UUDunya.I.Ev.Yenile(); break;
                    case "panel": Kapat(); Panel(s, p.Length > 2 ? int.Parse(p[2]) : 0); break;
                    case "seviye": UUSave.level = n; a.RefreshHome(); if (UUDunya.I != null) UUDunya.I.Ev.Yenile(); break;
                    case "jeton": UUSave.coins = n; a.RefreshHome(); a.Hud.Refresh(); break;
                    case "stok": UUSave.bUndo = UUSave.bStrainer = UUSave.bMagnet = UUSave.bGlass = n; a.Hud.Refresh(); break;
                    case "ev": Kapat(); a.ShowHome(); break;
                    case "bolum": Kapat(); a.PlayLevel(n); if (p.Length > 2) a.Board.Yerlestir(); break;
                    case "oynat": Kapat(); a.Play(); break;
                    case "gunluk": Kapat(); a.PlayDaily(); break;
                    case "oyna": a.Board.StartCoroutine(a.Board.VideoPlay(n, p.Length > 2 ? int.Parse(p[2]) / 100f : .34f)); break;
                    case "vitrin": a.Board.DebugShowcase(n / 100f); break;
                    case "raf": a.Board.DebugRaf(n == 0 ? 2 : n); break;
                    case "doldur": a.Board.DebugEmptyWater(); break;
                    case "geri": a.Board.UseUndo(); a.Hud.Refresh(); break;
                    case "karistir": a.Board.UseShuffle(); break;
                    case "miknatis": a.Board.UseMagnet(); break;
                    case "yan": a.Board.UseSide(n == 1); break;
                    case "yuva": a.Board.UseExtraSlot(); break;
                    case "ipucu": a.Board.ShowHint(); break;
                    case "musteri": a.Board.DebugMusteri(n == 1); break;
                    case "kazan": a.Board.DebugWin(); break;
                    case "kenar": UUKenar.DenemeUst = n / 1000f; UUKenar.DenemeAlt = p.Length > 2 ? int.Parse(p[2]) / 1000f : 0; break;
                    case "dil": UUSave.lang = s; a.OnLanguageChanged(); break;
                    case "sakin": UUSave.reduceMotion = n == 1; break;
                    case "arayuz": foreach (var c in FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None)) if (c.isRootCanvas) c.enabled = n == 1; break;      // 0: yalniz 3B sahne (gorsel zemini)
                    case "buyuk": UUSave.big = n == 1; UUBuyuk.Yenile(); a.OnLanguageChanged(); break;
                    case "perde": UUGecis.Yap(() => a.PlayLevel(n)); break;
                    case "karo": { var b = a.Board; int say = b.G.tiles.Length, dogru = 0, acik = 0; for (int i = 0; i < say; i++) if (b.G.alive[i] && b.DebugAcik(i)) { acik++; if (b.DebugIsin(b.DebugEkran(i)) == i) dogru++; } Debug.Log("KARO|acik " + acik + " isinla bulunan " + dogru); break; }
                    case "yer": { var v = a.Board.DebugEkran(n); Debug.Log("YER|" + n + "|" + v.x.ToString("0") + "|" + (Screen.height - v.y).ToString("0") + "|" + Screen.width + "x" + Screen.height); break; }
                    case "acik": { var l = new List<string>(); for (int i = 0; i < a.Board.G.tiles.Length; i++) if (a.Board.G.alive[i] && a.Board.DebugAcik(i)) { var v = a.Board.DebugEkran(i); l.Add(i + ":" + a.Board.G.tiles[i].kind + ":" + v.x.ToString("0") + ":" + (Screen.height - v.y).ToString("0")); } Debug.Log("ACIK|" + string.Join(",", l)); break; }
                    case "durum": Debug.Log("DURUM|" + a.Board.DebugDurum() + " pencere " + a.ModalCount() + " ev " + a.HomeOpen + " kilit " + a.Board.InputLocked); break;
                    default: Debug.Log("KOMUT?|" + k); break;
                }
            }
            catch (Exception e) { Debug.Log("KOMUT_HATA|" + k + "|" + e); }
        }
        // magaza kareleri: pencereyi ornek icerikle acar
        static void Panel(string ad, int n)
        {
            switch (ad)
            {
                case "dukkanlar": UUJourneyMap.Show(); break; case "dukkan": UUStopCard.Show(n, null); break; case "harita": UULevelMap.Show(161, 200, UUJourney.Name(8)); break;
                case "carsi": UUShop.Show(); break; case "siparis": UUOrdersPanel.Show(); break; case "hafta": UUHafta.DebugSet(n > 0 ? n : 52); UUHaftaPanel.Show(); break;
                case "gunluk": UUDailyCard.Show(); break; case "kazan": UUWin.Show(Mathf.Max(1, n), true, 64, 14, 5, 3, null); break; case "kutlama": UUMilestone.Show(Mathf.Max(50, n), null); break;
                default: Debug.Log("KOMUT?|panel " + ad); break;
            }
        }
        static void Kapat() { foreach (Transform c in UUApp.I.ModalRoot) Destroy(c.gameObject); UUApp.I.Board.InputLocked = UUApp.I.HomeOpen; }
    }
}
