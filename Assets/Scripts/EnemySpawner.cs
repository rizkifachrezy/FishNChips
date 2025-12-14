using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject skeletonPrefab; // Tempat naruh cetakan skeleton
    public float spawnDelay = 10f;    // Muncul tiap 10 detik

    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while (true) // Loop selamanya
        {
            // Munculkan Skeleton di posisi Spawner ini
            Instantiate(skeletonPrefab, transform.position, Quaternion.identity);
            
            // Tunggu 10 detik
            yield return new WaitForSeconds(spawnDelay);
        }
    }
}