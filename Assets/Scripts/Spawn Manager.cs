using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject[ ] ghostPrefabs;
    private float spawnRangeX = -7;
    private float spawnRangeXZ = -40;
    private float spawnY = -1.5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating("SpawnRandomGhost", 2, 1.5f);
    }

    // Update is called once per frame
    void Update()
    {
      
    }

    void SpawnRandomGhost()
      {
        int ghostIndex = Random.Range(0, ghostPrefabs.Length);
        Vector3 spawnPos = new Vector3(Random.Range(spawnRangeX, -spawnRangeX), spawnY, spawnRangeXZ);

        Instantiate(ghostPrefabs[ghostIndex], spawnPos, ghostPrefabs[ghostIndex].transform.rotation);
      }
    
}
