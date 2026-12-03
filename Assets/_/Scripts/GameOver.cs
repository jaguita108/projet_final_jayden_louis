using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    [SerializeField] private string menuSceneName = "MainMenu";
    [SerializeField] private string endSceneName = "Fin";

    [SerializeField] private string gameSceneName = "Game";

    public void RestartGame()
    {
        Time.timeScale = 1f;

        // Recommence le niveau où le joueur est mort, ou le niveau 1 si on ne le connaît pas
        string target = string.IsNullOrEmpty(LevelTracker.LastLevel) ? gameSceneName : LevelTracker.LastLevel;
        SceneManager.LoadScene(target);
    }

    // Pour l'écran de fin : on repart toujours du début
    public void RestartFromStart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameSceneName);
    }

    // Recommence la scène en cours
    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Retourne au menu principal
    public void BackToMenu()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene(menuSceneName);
    }

    // Charge la scène de fin
    public void LoadEndScene()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene(endSceneName);
    }
}
