using UnityEngine;

public class StarSpawner : MonoBehaviour
{
    public GameObject starPrefab;
    public int starCount = 20;

    public float minX = -3f;
    public float maxX = 3f;

    public float minZ = 10f;
    public float maxZ = 50f;

    public float spawnY = 0.5f;

    void Start()
    {
        for (int i = 0; i < starCount; i++)
        {
            float randomX = Random.Range(minX, maxX);
            float randomZ = Random.Range(minZ, maxZ);

            Vector3 spawnPosition = new Vector3(
                randomX, spawnY, randomZ);

            Instantiate(starPrefab, spawnPosition,
                starPrefab.transform.rotation);
        }
    }
}