using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] GameObject prefab;
    [SerializeField] int maxSpawn = 10;
    [SerializeField] float spawnEvery = 2f;

    int spawned;
    float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer < spawnEvery || spawned >= maxSpawn) return;
        timer = 0;
        spawned++;
        Spawn();
    }

    void Spawn() => Instantiate(prefab, transform.position, transform.rotation);
}