using System.Collections.Generic;
using UnityEngine;

public class Survivor : MonoBehaviour
{
    public string ad;
    public int yas;
    public string cinsiyet, yetenek;
    public bool oyuncuYakin;

    public List<string> adlarErkek = new List<string> { "Rick", "Carl", "Daryl" };
    public List<string> adlarKadin = new List<string> { "Carol", "Maggie", "Sasha" };
    public List<string> yetenekler = new List<string> { "Farmer", "Fighter", "Engineer", "Doctor" };

    EvKontrol evKontrol;
    SurvivorKontrol survivorKontrol;

    void Start()
    {
        evKontrol = FindObjectOfType<EvKontrol>();
        survivorKontrol = FindObjectOfType<SurvivorKontrol>();

        cinsiyet = Random.Range(0, 2) == 0 ? "Erkek" : "Kadın";

        if (cinsiyet == "Erkek")
        {
            int rastgeleAd = Random.Range(0, adlarErkek.Count);
            ad = adlarErkek[rastgeleAd];
        }
        else
        {
            int rastgeleAd = Random.Range(0, adlarKadin.Count);
            ad = adlarKadin[rastgeleAd];
        }

        yas = Random.Range(12, 70);

        int rastgeleYetenek = Random.Range(0, yetenekler.Count);
        yetenek = yetenekler[rastgeleYetenek];

        Debug.Log(cinsiyet + " " + ad + " " + yas + " " + yetenek);
    }

    void Update()
    {
        oyuncuYakin = Physics2D.OverlapCircle(transform.position, 1.5f, LayerMask.GetMask("Oyuncu"));

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (oyuncuYakin)
                SurvivorKabul();
            else
                Debug.Log("yakin degil");
        }
    }

    public void SurvivorKabul()
    {
        Survivor[] survivorListesi = FindObjectsOfType<Survivor>();
        for (int i = 0; i < survivorListesi.Length; i++)
        {
            Survivor survivor = survivorListesi[i].GetComponent<Survivor>();
            if (survivor != null)
            {
                survivor.YakinlikKontrol();
            }
        }
    }

    public void YakinlikKontrol()
    {
        evKontrol = FindObjectOfType<EvKontrol>();
        if (evKontrol.evSayisi > survivorKontrol.survivorCount)
        {
            survivorKontrol = FindObjectOfType<SurvivorKontrol>();
            survivorKontrol.spawnedSurvivor = null;
            survivorKontrol.survivorCount++;
            survivorKontrol.survivorCountText.text = survivorKontrol.survivorCount.ToString();
            Destroy(gameObject);
        }
        else
            Debug.Log(evKontrol.evSayisi + " no more room");
    }
}
