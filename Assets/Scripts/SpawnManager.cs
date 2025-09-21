using UnityEngine;

public class SpawnManager : MonoBehaviour
{

    public GameObject[] asteroids;

    public GameObject[] spawnAreas;

    public float repeatRate;
    void Start()
    {
        InvokeRepeating("SpawnAsteroid", 0.1f, repeatRate);
    }

    void SpawnAsteroid()
    {
        int randomIndex = Random.Range(0, asteroids.Length);
        GameObject randomSpawn = spawnAreas[Random.Range(0, spawnAreas.Length)];

        BoxCollider box = randomSpawn.GetComponent<BoxCollider>();

        Bounds bounds = box.bounds;

        float randomX = Random.Range(bounds.min.x, bounds.max.x);
        float randomZ = Random.Range(bounds.min.z, bounds.max.z);

        Vector3 randomPos = new Vector3(randomX, 0.5f, randomZ);

        Instantiate(asteroids[randomIndex], randomPos, asteroids[randomIndex].transform.rotation);
    }
}
