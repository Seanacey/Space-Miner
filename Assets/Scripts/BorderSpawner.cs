using UnityEngine;

public class BorderSpawner : MonoBehaviour
{

    public GameObject asteroid;

    public GameObject spawnArea;

    public float repeatRate;
    void Start()
    {
        InvokeRepeating("SpawnAsteroid", 0.1f, repeatRate);
    }

    void SpawnAsteroid()
    {
        GameObject randomSpawn = spawnArea;

        BoxCollider box = randomSpawn.GetComponent<BoxCollider>();

        Bounds bounds = box.bounds;

        float randomX = Random.Range(bounds.min.x, bounds.max.x);
        float randomZ = Random.Range(bounds.min.z, bounds.max.z);

        Vector3 randomPos = new Vector3(randomX, 0.5f, randomZ);

        Instantiate(asteroid, randomPos, spawnArea.transform.rotation);
    }
}
