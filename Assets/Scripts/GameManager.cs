using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] Hp playerHp;
    [SerializeField] string gameOverScene = "GameOver";
    [SerializeField] string victoryScene = "Victory";
    [SerializeField] float victoryCheckInterval = 0.5f;

    bool finished;
    bool enemiesSeen;
    float nextCheck;

    void Start()
    {
        FindPlayer();

        if (playerHp != null)
            playerHp.Died += OnPlayerDied;
        else
            Debug.LogError("Assign the player's Hp to GameManager.", this);
    }

    void FindPlayer()
    {
        if (playerHp != null) return;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) playerHp = player.GetComponent<Hp>();
    }

    void OnDestroy()
    {
        if (playerHp != null) playerHp.Died -= OnPlayerDied;
    }

    void Update()
    {
        if (finished || Time.time < nextCheck) return;
        nextCheck = Time.time + victoryCheckInterval;

        EnemySpawner[] spawners = FindObjectsByType<EnemySpawner>(FindObjectsSortMode.None);
        foreach (EnemySpawner spawner in spawners)
        {
            if (!spawner.FinishedSpawning) return;
        }

        int enemies = FindObjectsByType<EnemyTacticalAgent>(FindObjectsSortMode.None).Length;
        if (enemies > 0) enemiesSeen = true;

        if (enemies == 0 && (spawners.Length > 0 || enemiesSeen))
            Finish(victoryScene);
    }

    void OnPlayerDied()
    {
        Finish(gameOverScene);
    }

    void Finish(string scene)
    {
        if (finished) return;
        finished = true;
        SceneManager.LoadScene(scene);
    }

    public void Restart()
    {
        finished = false;
        enemiesSeen = false;
        nextCheck = 0f;

        FindPlayer();
        if (playerHp != null)
            playerHp.HpRestart();

        EnemySpawner[] spawners = FindObjectsByType<EnemySpawner>(FindObjectsSortMode.None);
        foreach (EnemySpawner spawner in spawners)
            spawner.RestartSpawner();
    }
}