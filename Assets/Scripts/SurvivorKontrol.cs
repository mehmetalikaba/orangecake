using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SurvivorKontrol : MonoBehaviour
{
    public bool canSpawn, survivorSpawned;
    public GameObject survivor, spawnedSurvivor;
    public int survivorCount, survivorSpawnRate;
    public Transform survivorSpawnLocation;
    public Text survivorCountText;

    void Start()
    {
        survivorCountText.text = survivorCount.ToString();
        survivorSpawnRate = Random.Range(3, 12);
    }

    void Update()
    {
        if (!survivorSpawned && spawnedSurvivor == null && canSpawn)
            StartCoroutine(SurvivorSpawner());
    }

    IEnumerator SurvivorSpawner()
    {
        survivorSpawned = true;
        yield return new WaitForSeconds(survivorSpawnRate);
        SpawnSurvivor();
    }

    public void SpawnSurvivor()
    {
        spawnedSurvivor = Instantiate(survivor, survivorSpawnLocation.transform.position, Quaternion.identity);
        survivorSpawnRate = Random.Range(3, 12);
        survivorSpawned = false;
    }
}
