using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawn : MonoBehaviour
{
    public GameObject enemyPrefab;
    private GameObject[] spawnPoints;
    public float timebtwSpawn = 20f;
    void Start()
    {
        spawnPoints = GameObject.FindGameObjectsWithTag("SpawnPoint");
        InvokeRepeating("EnemySpawner", 5f, timebtwSpawn);
        
    }

    
    void EnemySpawner()
    {
        for (int i = 0; i < spawnPoints.Length; i++)
        {
            Vector3 offset = new Vector3(Random.Range(-3, 3), 0, Random.Range(-2, 2));
            Vector3 position = spawnPoints[i].transform.position + offset;
            Vector3 euler = new Vector3(0, Random.Range(0, 360), 0);
            Quaternion rotation = Quaternion.Euler(euler);
            Instantiate(enemyPrefab, position, rotation);
        }
    }
}
