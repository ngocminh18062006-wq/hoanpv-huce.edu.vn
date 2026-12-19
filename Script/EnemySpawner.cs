using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject[] enemies;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private float spawnTime = 1f;
    [SerializeField] private GameObject bossPrefabs;
    [SerializeField] private Transform bossSpawnPoint;
    void Start()
    {
        StartCoroutine(SpawnEnemy());
    }
    private IEnumerator SpawnEnemy()
    {
        while (!GameManager.Instance.bossSpawned)
        {
            yield return new WaitForSeconds(spawnTime);
            if (GameManager.Instance.bossSpawned)
            {
                AudioManager.Instance.PlayBossAudio();
                break;
            }

            GameObject Enemy = enemies[Random.Range(0, enemies.Length)];
            Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
            Instantiate(Enemy, spawnPoint.position, Quaternion.identity);
        }
        spawnBoss();
    }
    private void spawnBoss()
    {
        Instantiate(bossPrefabs, bossSpawnPoint.position, Quaternion.identity);
    }
}
