using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class OyunKontrol : MonoBehaviour
{
    public int zaman, gun;
    public Text zamanText, gunText;

    void Start()
    {
        StartCoroutine(GunDongu());
    }

    IEnumerator GunDongu()
    {
        while (true)
        {
            if (zaman >= 1440)
            {
                gun++;
                gunText.text = "Day: " + gun.ToString();
                zaman = 0;
            }

            yield return new WaitForSeconds(1f);
            zaman += 1;

            int saat = zaman / 60;
            int kalanDakika = zaman % 60;

            string zamanTexti = $"{saat:D2}:{kalanDakika:D2}";
            zamanText.text = zamanTexti;
        }
    }
}
