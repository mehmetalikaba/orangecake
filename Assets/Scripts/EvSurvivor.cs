using UnityEngine;
using UnityEngine.UI;

public class EvSurvivor : MonoBehaviour
{
    public GameObject kontrolPaneli;
    public bool oyuncuYakin;

    void Start()
    {
        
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
}
