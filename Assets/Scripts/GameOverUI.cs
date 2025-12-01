using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    [Header("Texts")]
    public TMP_Text modeText;
    public TMP_Text finalScoreText;
    public TMP_Text distanceTimeText;

    private bool isShown = false;

    /// <summary>
    /// 在 Game Over 时调用，显示结果
    /// </summary>
    public void Show(GameMode mode, int finalScore, float distance, float timeSeconds)
    {
        isShown = true;
        gameObject.SetActive(true);

        // 模式标题
        switch (mode)
        {
            case GameMode.ThirtySegments:
                modeText.text = "Mode: Distance (30 Segments)";
                break;
            case GameMode.Endless:
            default:
                modeText.text = "Mode: Endless";
                break;
        }

        // 分数
        finalScoreText.text = "Final Score: " + finalScore;

        // 距离 + 时间
        distanceTimeText.text =
            $"Distance: {distance:0.0} m   Time: {timeSeconds:0.0} s";
    }

    // === 按钮事件 ===

    public void OnClickRestart()
    {
        if (!isShown) return;

        SceneManager.LoadScene("SampleScene");   // 确保名字和你的游戏场景一致
    }

    public void OnClickMenu()
    {
        if (!isShown) return;

        SceneManager.LoadScene("MainMenu");      // 确保名字和主菜单场景一致
    }
}
