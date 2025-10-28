
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    void Awake()
    {
        if (Instance == null) {
            Instance = this;
            DontDestroyOnLoad(gameObject);
    }
        else
            Destroy(gameObject);
    }

    // Call this when a balloon is popped successfully
    public void LoadNextLevel()
    {
        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        int total = SceneManager.sceneCountInBuildSettings;

        int nextIndex = currentIndex + 1;
        if (nextIndex < total)
        {
            SceneManager.LoadScene(nextIndex);
        }
        else
        {
            // Last level reached — you can loop, show victory, or reload Level1
            // For now, go back to first scene:
            SceneManager.LoadScene(0);
        }
    }

    // Call this when the balloon disappears (player failed) -> restart same level
    public void RestartLevel()
    {
        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentIndex);
    }
}
