using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelTracker : MonoBehaviour
{
    // Nom du dernier niveau joué (conservé quand on change de scène)
    public static string LastLevel;

    private void Start()
    {
        LastLevel = SceneManager.GetActiveScene().name;
    }
}