using UnityEngine;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] GameObject[] enemyPrefab;
    [SerializeField] Transform player;
    [SerializeField] float spawnRadiusX = 10f;
    [SerializeField] float spawnRadiusY = 10f;
    [SerializeField] float minSpawnDistance = 5f;
    [SerializeField] float spawnInterval = 0.1f;

    //red
    [SerializeField] int redPoolSize = 50;

    //green
    [SerializeField] int greenPoolSize = 10;
    
    //Purple
    [SerializeField] int purplePoolSize = 20;
    
    //White
    [SerializeField] int whitePoolSize = 8;

    //Black
    [SerializeField] int blackPoolSize = 5;

    List<GameObject> enemyPool = new List<GameObject>();
    float timer;
    PlayerMovement playerMovement;

    void Start()
    {
        playerMovement = FindAnyObjectByType<PlayerMovement>();
        // Initialize the object pool
        for (int i = 0; i < redPoolSize; i++)
        {
            GameObject redEnemy = Instantiate(enemyPrefab[0], Vector2.zero, Quaternion.identity);
            redEnemy.SetActive(false);
            enemyPool.Add(redEnemy);
        }

        for (int i = 0; i < greenPoolSize; i++)
        {
            GameObject greenEnemy = Instantiate(enemyPrefab[1], Vector2.zero, Quaternion.identity);
            greenEnemy.SetActive(false);
            enemyPool.Add(greenEnemy);
        }
        

        for (int i = 0; i < purplePoolSize; i++)
        {
            GameObject purpleEnemy = Instantiate(enemyPrefab[2], Vector2.zero, Quaternion.identity);
            purpleEnemy.SetActive(false);
            enemyPool.Add(purpleEnemy);
        }

        for (int i = 0; i < whitePoolSize; i++)
        {
            GameObject whiteEnemy = Instantiate(enemyPrefab[3], Vector2.zero, Quaternion.identity);
            whiteEnemy.SetActive(false);
            enemyPool.Add(whiteEnemy);
        }

        for (int i = 0; i < blackPoolSize; i++)
        {
            GameObject blackEnemy = Instantiate(enemyPrefab[4], Vector2.zero, Quaternion.identity);
            blackEnemy.SetActive(false);
            enemyPool.Add(blackEnemy);
        }
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            SpawnEnemy();
            timer = 0f;
        }
    }

    void SpawnEnemy()
    {
        GameObject enemy = GetPooledEnemy();
        if (enemy != null)
        {
            Vector2 spawnPosition = GetValidSpawnPosition();
            enemy.transform.position = spawnPosition;
            enemy.SetActive(true);
        }
    }

    GameObject GetPooledEnemy()
    {
        foreach (GameObject enemy in enemyPool)
        {
            if (!enemy.activeInHierarchy)
            {
                enemy.transform.position = new Vector3(enemy.transform.position.x + Random.Range(1f, 5f), enemy.transform.position.y + Random.Range(1f, 5f), 0f);
                return enemy;
            }
        }
        return null; // Pool exhausted, no available enemies to spawn
    }

    Vector2 GetValidSpawnPosition()
    {
        Vector2 spawnPosition;
        do
        {
            //Vector2 randomDirection = Random.insideUnitCircle.normalized;
            //if (randomDirection.y <= 0)
            //{
            //    randomDirection = new Vector2(randomDirection.x, Random.Range(0.0f, 0.5f));
            //}

            float xPos = Random.Range(-1.0f, 1.0f);
            float yPos;
            if (!playerMovement.hasMoved)
            {
                yPos = Random.Range(0f, 0.5f);
            }
            else
            {
                yPos = Random.Range(-0.2f, 1.0f);
            }
            Vector2 randomDirection = new Vector2(xPos, yPos).normalized;

            float randomXDistance = Random.Range(minSpawnDistance, spawnRadiusX);
            float randomYDistance = Random.Range(minSpawnDistance, spawnRadiusY);
            spawnPosition = player.position + new Vector3(randomDirection.x * randomXDistance, randomDirection.y * randomYDistance);
            //Debug.Log(randomDirection);
        }
        while (Vector2.Distance(player.position, spawnPosition) < minSpawnDistance);

        return spawnPosition;
    }
}
