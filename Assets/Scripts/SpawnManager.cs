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

        Vector3 randomPos;
        Transform player = GameObject.FindGameObjectWithTag("Player").transform;
        float safeRadius = 10f;

        int attempts = 0;
        do
        {
            float randomX = Random.Range(bounds.min.x, bounds.max.x);
            float randomZ = Random.Range(bounds.min.z, bounds.max.z);
            randomPos = new Vector3(randomX, 0.5f, randomZ);
            attempts++;
        }
        while (Vector3.Distance(randomPos, player.position) < safeRadius && attempts < 10);

        Instantiate(asteroids[randomIndex], randomPos, asteroids[randomIndex].transform.rotation);
    }
}
