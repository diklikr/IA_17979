using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] GameObject prefab;
    [SerializeField] int maxSpawn = 10;
    [SerializeField] float spawnEvery = 2f;

    int spawned;
    float timer;
    bool started;

    public bool FinishedSpawning => started && spawned >= maxSpawn;

    void Start()
    {
        RestartSpawner();
    }

    public void RestartSpawner()
    {
        spawned = 0;
        timer = 0f;
        started = true;
    }

    void Update()
    {
        if (spawned >= maxSpawn) return;

        timer += Time.deltaTime;
        if (timer < spawnEvery) return;

        if (prefab == null)
        {
            Debug.LogError("Assign an enemy prefab to this spawner.", this);
            enabled = false;
            return;
        }

        timer = 0f;
        Spawn();
        spawned++;
    }

    void Spawn()
    {
        Instantiate(prefab, transform.position, transform.rotation);
    }
}