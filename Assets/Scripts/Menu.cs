using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    void Awake()
    {
        string scene = SceneManager.GetActiveScene().name;
        if (scene == "GameOver" || scene == "Victory")
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    public void StartGame()
    {
        SceneManager.LoadScene("Level");
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.sceneLoaded -= OnLevelLoaded;
        SceneManager.sceneLoaded += OnLevelLoaded;
        SceneManager.LoadScene("Level");
    }

    static void OnLevelLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != "Level") return;

        SceneManager.sceneLoaded -= OnLevelLoaded;

        GameManager manager = Object.FindFirstObjectByType<GameManager>();
        if (manager != null)
            manager.Restart();
        else
            Debug.LogError("Level needs a GameManager.");
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}