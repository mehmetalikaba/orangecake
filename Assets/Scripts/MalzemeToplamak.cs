using UnityEngine;

public class MalzemeToplamak : MonoBehaviour
{
    public bool oyuncuYakin, odun, tas;
    public int kazanim;

    public MalzemeKontrol malzemeKontrol;

    void Start()
    {
        malzemeKontrol = FindObjectOfType<MalzemeKontrol>();

        if (odun)
            kazanim = Random.Range(7, 9);
        if (tas)
            kazanim = Random.Range(3, 5);
    }

    void Update()
    {
        oyuncuYakin = Physics2D.OverlapCircle(transform.position, 1.5f, LayerMask.GetMask("Oyuncu"));

        if (Input.GetMouseButtonDown(0))
        {
            if (oyuncuYakin)
                ToplamaIslemi();
        }
    }

    public void ToplamaIslemi()
    {
        if (odun)
        {
            malzemeKontrol.odunSayisi += kazanim;
            kazanim = Random.Range(7, 9);

        }
        else if (tas)
        {
            malzemeKontrol.tasSayisi += kazanim;
            kazanim = Random.Range(3, 5);

        }
    }
}
