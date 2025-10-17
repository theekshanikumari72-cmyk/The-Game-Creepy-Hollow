using UnityEngine;

public class PumpkinSpawnManager : MonoBehaviour
{
    [Header("Pumpkin Settings")]
    public GameObject[] pumpkinPrefabs;   // Assign all 5 pumpkin variants here
    public int pumpkinCount = 10;         // Number of pumpkins to spawn

    [Header("Spawn Area Ranges")]
    public float minX = -10f;
    public float maxX = 10f;
    public float minZ = -10f;
    public float maxZ = 40f;
    public float spawnY = -2f;           // Height for the pumpkins (adjust to prefab pivot)

    void Start()
    {
        SpawnPumpkins();
    }

    void SpawnPumpkins()
    {
        for (int i = 0; i < pumpkinCount; i++)
        {
            Vector3 randomPos = GetRandomPosition();

            // Pick a random pumpkin variant
            int randomIndex = Random.Range(0, pumpkinPrefabs.Length);
            GameObject pumpkinPrefab = pumpkinPrefabs[randomIndex];

            // Spawn pumpkin
            Instantiate(pumpkinPrefab, randomPos, Quaternion.identity);
        }
    }

    Vector3 GetRandomPosition()
    {
        float x = Random.Range(minX, maxX);
        float z = Random.Range(minZ, maxZ);
        float y = spawnY;

        return new Vector3(x, y, z);
    }
}
