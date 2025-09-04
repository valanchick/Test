using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private float spawnInterval = 5f;
    [SerializeField] private int maxEnemies = 4;

    private int currentEnemyCount = 0;
    private Transform player;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        if (player == null)
        {
            Debug.LogError("Player not found! Make sure player has 'Player' tag.");
            return;
        }

        StartCoroutine(SpawnEnemies());
    }

    private IEnumerator SpawnEnemies()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);

            if (currentEnemyCount < maxEnemies)
            {
                SpawnEnemy();
            }
        }
    }

    private void SpawnEnemy()
    {
        GameObject enemy = Instantiate(enemyPrefab, transform.position, Quaternion.identity);
        EnemyBehaviour enemyBehaviour = enemy.GetComponent<EnemyBehaviour>();

        if (enemyBehaviour != null && player != null)
        {
            enemyBehaviour.SetPlayer(player);
        }
        else
        {
            Debug.LogError("EnemyBehaviour component not found on enemy prefab!");
        }

        currentEnemyCount++;

        EnemyHealth enemyHealth = enemy.GetComponent<EnemyHealth>();
        if (enemyHealth != null)
        {
            enemyHealth.OnEnemyDestroyed += EnemyDestroyed;
        }
    }

    public void EnemyDestroyed()
    {
        currentEnemyCount--;
    }

    private void OnDestroy()
    {
        EnemyHealth[] allEnemies = FindObjectsOfType<EnemyHealth>();
        foreach (EnemyHealth enemy in allEnemies)
        {
            enemy.OnEnemyDestroyed -= EnemyDestroyed;
        }
    }
}