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
        if (playerHp == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) playerHp = p.GetComponent<Hp>();
        }

        if (playerHp != null) playerHp.Died += OnPlayerDied;
    }

    void OnDestroy()
    {
        if (playerHp != null) playerHp.Died -= OnPlayerDied;
    }

    void Update()
    {
        if (finished || Time.time < nextCheck) return;
        nextCheck = Time.time + victoryCheckInterval;

        // Only count enemies (EnemyTacticalAgent) that are still alive in the scene
        int count = FindObjectsByType<EnemyTacticalAgent>(FindObjectsSortMode.None).Length;
        if (count > 0) enemiesSeen = true;

        if (enemiesSeen && count == 0) Finish(victoryScene);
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
}