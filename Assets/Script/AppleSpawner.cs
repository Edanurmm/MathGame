using UnityEngine;

public class AppleSpawner : MonoBehaviour
{
    public GameObject appleGreenPrefab;
    public GameObject appleRedPrefab;

    // Elmalarýn spawn olabileceði alan sýnýrlarý
    public float minX = -8f;
    public float maxX = 8f;
    public float minZ = -8f;
    public float maxZ = 8f;
    public float spawnY = 0.8f;

    public void SpawnApples(int greenCount, int redCount)
    {
        for (int i = 0; i < greenCount; i++)
        {
            Vector3 pos = GetRandomPosition();
            Instantiate(appleGreenPrefab, pos, Quaternion.identity);
        }

        for (int i = 0; i < redCount; i++)
        {
            Vector3 pos = GetRandomPosition();
            Instantiate(appleRedPrefab, pos, Quaternion.identity);
        }
    }

    Vector3 GetRandomPosition()
    {
        float x = Random.Range(minX, maxX);
        float z = Random.Range(minZ, maxZ);
        return new Vector3(x, spawnY, z);
    }
}