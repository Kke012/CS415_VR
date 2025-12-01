using UnityEngine;
using UnityEngine.SceneManagement;

public class GameModeManager : MonoBehaviour
{
    public static GameModeManager Instance { get; private set; }
    
    public GameMode CurrentMode { get; private set; } = GameMode.Endless;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void StartThirtyMode()
    {
        CurrentMode = GameMode.ThirtySegments;
        SceneManager.LoadScene("SampleScene");
    }

    public void StartEndlessMode()
    {
        CurrentMode = GameMode.Endless;
        SceneManager.LoadScene("SampleScene");
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
