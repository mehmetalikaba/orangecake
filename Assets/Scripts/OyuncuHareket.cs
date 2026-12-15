using UnityEngine;
using UnityEngine.UI;

public class OyuncuHareket : MonoBehaviour
{
    public float moveSpeed, rotationSpeed, kontrolMesafesi;
    public Text infoText;

    void Update()
    {
        OyuncuHareketleri();
        EnYakinObjeYazdirici();   
    }

    public void OyuncuHareketleri()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 moveDirection = new Vector3(horizontal, vertical, 0f).normalized;

        if (moveDirection != Vector3.zero)
        {
            transform.Translate(moveDirection * moveSpeed * Time.deltaTime, Space.World);

            float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle - 90f);
        }
    }

    public void EnYakinObjeYazdirici()
    {
        GameObject[] gameObjects = FindObjectsOfType<GameObject>();
        GameObject enYakinObje = null;
        float enKisaMesafe = Mathf.Infinity;

        foreach (GameObject obj in gameObjects)
        {
            if (obj == this.gameObject)
                continue;

            float mesafe = Vector3.Distance(transform.position, obj.transform.position);

            if (mesafe <= kontrolMesafesi && mesafe < enKisaMesafe)
            {
                enKisaMesafe = mesafe;
                enYakinObje = obj;
            }
        }

        if (enYakinObje != null && enYakinObje.GetComponent<RectTransform>() == null)
        {
            if (enYakinObje.GetComponent<Survivor>() != null)
                infoText.text = enYakinObje.GetComponent<Survivor>().ad;
            else
                infoText.text = enYakinObje.name;
        }
        else
            infoText.text = "";
    }
}
