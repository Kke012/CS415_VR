using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class PlayerHUD : MonoBehaviour
{
    public PlayerRigController player;

    public TMP_Text healthText;
    public TMP_Text speedText;
    public TMP_Text scoreText;
    public TMP_Text distanceText;

    public Slider healthSlider;   // 血条

    private void Start()
    {
        // 如果没手动拖 Player，就自动找一次
        if (player == null)
        {
            player = FindObjectOfType<PlayerRigController>();
        }
    }

    private void Update()
    {
        if (player == null) return;

        // 血量数字
        if (healthText != null)
        {
            healthText.text = $"{player.currentHealth}/{player.maxHealth}";
        }

        // 血条
        if (healthSlider != null)
        {
            healthSlider.maxValue = player.maxHealth;
            healthSlider.value = player.currentHealth;
        }

        // 速度
        if (speedText != null)
        {
            speedText.text = $"{player.CurrentSpeed:0.0} m/s";
        }

        // 分数
        if (scoreText != null)
        {
            scoreText.text = $"Score: {player.score}";
        }

        // 距离
        if (distanceText != null)
        {
            distanceText.text = $"Distance: {player.Distance:0.0} m";
        }
    }
}
