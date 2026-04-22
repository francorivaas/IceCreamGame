using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject[] ballPrefabs;
    public Transform[] spawnPoints;

    public float spawnRate = 1f;
    public float correctColorChance = 0.4f;

    private float timer;
    private bool spawning = false;

    public void StartSpawning()
    {
        spawning = true;
    }

    public void StopSpawning()
    {
        spawning = false;
    }

    void Update()
    {
        if (!spawning) return;

        timer += Time.deltaTime;

        if (timer >= spawnRate)
        {
            SpawnBall();
            timer = 0f;
        }
    }

    void SpawnBall()
    {
        int spawnIndex = Random.Range(0, spawnPoints.Length);
        Transform spawnPoint = spawnPoints[spawnIndex];

        IceCreamColor neededColor = GameManager.Instance.orderManager.GetNextColor();

        GameObject prefabToSpawn;

        if (Random.value < correctColorChance)
        {
            prefabToSpawn = GetPrefabByColor(neededColor);
        }
        else
        {
            prefabToSpawn = ballPrefabs[Random.Range(0, ballPrefabs.Length)];
        }

        Instantiate(prefabToSpawn, spawnPoint.position, Quaternion.identity);
    }

    GameObject GetPrefabByColor(IceCreamColor color)
    {
        foreach (var prefab in ballPrefabs)
        {
            if (prefab.GetComponent<IceCreamBall>().color == color)
                return prefab;
        }
        return ballPrefabs[0];
    }
}