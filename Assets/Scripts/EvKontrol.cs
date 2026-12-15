using UnityEngine;
using UnityEngine.UI;

public class EvKontrol : MonoBehaviour
{
    public int evSayisi;
    public Text evSayisiText;

    void Start()
    {
        evSayisiText.text = evSayisi.ToString();
    }

    void Update()
    {

    }
}
