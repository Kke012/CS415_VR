using UnityEngine;

public class MainMenuUI : MonoBehaviour
{
    public void OnClickThirtySegments()
    {
        if (GameModeManager.Instance != null)
        {
            GameModeManager.Instance.StartThirtyMode();
        }
    }

    public void OnClickEndless()
    {
        if (GameModeManager.Instance != null)
        {
            GameModeManager.Instance.StartEndlessMode();
        }
    }
    public void OnClickQuit()
    {
        if (GameModeManager.Instance != null)
        {
            GameModeManager.Instance.QuitGame();
        }
    }
}
