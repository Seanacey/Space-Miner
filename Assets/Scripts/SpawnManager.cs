using UnityEngine;

public class SpawnManager : MonoBehaviour
{

    public GameObject[] asteroids;

    public GameObject[] spawnArea;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        InvokeRepeating("SpawnAsteroid", 0.1f, 0.5f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void SpawnAsteroid()
    {
        float randomX = Random.Range(-13, 13.1f);
        int randomIndex = Random.Range(0, asteroids.Length);
        int randomSpawn = Random.Range(0, spawnArea.Length);

        Bounds bounds = spawnArea[randomSpawn].GetComponent<Renderer>().bounds;

        Vector3 spawnPos = new Vector3 (randomX, 0.5f, -7);

        Vector3 spawnInside = new Vector3(Random.Range(bounds.min.x, bounds.max.x), 0.5f, Random.Range(bounds.min.z, bounds.max.z));

        Instantiate(asteroids[randomIndex], spawnInside, asteroids[randomIndex].transform.rotation);
    }
}
