using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [SerializeField] private GameObject obstaclePrefab;
    [SerializeField] private float spawnRate = 2f;
    [SerializeField] private float spawnDistance = 50f;
    [SerializeField] private Transform playerTransform;
    
    private float spawnTimer;

    private void Update()
    {
        spawnTimer += Time.deltaTime;
        
        if (spawnTimer >= spawnRate)
        {
            SpawnObstacle();
            spawnTimer = 0f;
        }
    }

    private void SpawnObstacle()
    {
        // Rastgele konum (x ekseni)
        float randomX = Random.Range(-3f, 3f);
        
        // Oyuncu ileriye spawnla
        Vector3 spawnPos = playerTransform.position + Vector3.forward * spawnDistance;
        spawnPos.x = randomX;
        spawnPos.y = 0.5f;
        
        Instantiate(obstaclePrefab, spawnPos, Quaternion.identity);
    }
}
