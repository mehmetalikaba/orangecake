using UnityEngine;
using UnityEngine.UI;

public class BosArazi : MonoBehaviour
{
    public GameObject kontrolPaneli;
    public GameObject[] binalar;
    public bool oyuncuYakin;
    public MalzemeKontrol malzemeKontrol;
    public Text infoText;

    void Start()
    {
        malzemeKontrol = FindObjectOfType<MalzemeKontrol>();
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
    }

    public void BinaEvOyuncuKur()
    {
        if (malzemeKontrol.odunSayisi > 10 && malzemeKontrol.tasSayisi > 10)
        {
            Instantiate(binalar[0], transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
        else
        {
            infoText.text = "Malzeme Yetersiz";
        }
    }
    public void BinaEvSurvivorKur()
    {
        if (malzemeKontrol.odunSayisi > 10 && malzemeKontrol.tasSayisi > 10)
        {
            Instantiate(binalar[1], transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
        else
        {
            infoText.text = "Malzeme Yetersiz";
        }
    }
    public void BinaOdunKur()
    {
        if (malzemeKontrol.odunSayisi > 10 && malzemeKontrol.tasSayisi > 10)
        {
            Instantiate(binalar[2], transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
        else
        {
            infoText.text = "Malzeme Yetersiz";
        }
    }
    public void BinaTasKur()
    {
        if (malzemeKontrol.odunSayisi > 10 && malzemeKontrol.tasSayisi > 10)
        {
            Instantiate(binalar[3], transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
        else
        {
            infoText.text = "Malzeme Yetersiz";
        }
    }
}