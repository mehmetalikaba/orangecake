using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BinaKontrol : MonoBehaviour
{
    public bool oyuncuYakin, sureBasladi, odun, tas;
    public int calisanSayisi, binaSeviyesi, uretimMiktari, uretimSuresi;
    public GameObject kontrolPaneli;
    public Text malzemeText;

    public MalzemeKontrol malzemeKontrol;

    void Start()
    {
        malzemeKontrol = FindObjectOfType<MalzemeKontrol>();

        if (calisanSayisi > 0)
        {
            uretimMiktari *= calisanSayisi;
            uretimSuresi *= calisanSayisi;
        }
        if (binaSeviyesi > 0)
        {
            uretimMiktari /= binaSeviyesi;
            uretimSuresi /= binaSeviyesi;
        }
    }

    void Update()
    {
        oyuncuYakin = Physics2D.OverlapCircle(transform.position, 1.5f, LayerMask.GetMask("Oyuncu"));

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (oyuncuYakin)
            {
                if (kontrolPaneli.activeSelf) kontrolPaneli.SetActive(false);
                else kontrolPaneli.SetActive(true);
            }
        }

        if (!sureBasladi && binaSeviyesi > 0 && calisanSayisi > 0)
            StartCoroutine(UretimBasladi());
    }

    public void Uretildi()
    {
        malzemeKontrol.odunSayisi += uretimMiktari;
        malzemeKontrol.odunSayisiText.text = malzemeKontrol.odunSayisi.ToString();
        sureBasladi = false;
    }

    IEnumerator UretimBasladi()
    {
        sureBasladi = true;
        yield return new WaitForSeconds(uretimSuresi);
        Uretildi();
    }

    public void BinaSeviyeArttir()
    {
        binaSeviyesi++;
    }
    public void BinaSeviyeAzalt()
    {
        binaSeviyesi--;
    }
    public void BinaCalisanArttir()
    {
        calisanSayisi++;
    }
    public void BinaCalisanAzalt()
    {
        calisanSayisi--;
    }
}