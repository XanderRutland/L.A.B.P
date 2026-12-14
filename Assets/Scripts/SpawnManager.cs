using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] powerUps;
    public float spawnDelay = 4.5f;
    public float spawnInterval = 15f;
    

    private float zRange = -24.6f;
    private float xRange = -24.8f;
    private float yRange = 0.50f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating("SpawnPowerUp", spawnDelay, spawnInterval);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void SpawnPowerUp ()
    {

        float randomX = Random.Range(-xRange, xRange);
        float randomZ = Random.Range(-zRange, zRange);
        int randomIndex = Random.Range(0, powerUps.Length);

        Vector3 spawnPos = new Vector3(randomX, yRange, randomZ);

        Instantiate(powerUps[randomIndex], spawnPos, powerUps[randomIndex].gameObject.transform.rotation); 
    }
        
        
}
