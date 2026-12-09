using UnityEngine;
using TMPro;

public class TextUpdater : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private TextMeshProUGUI scoreText;

    public void SetHealthText(int health)
    {
        healthText.SetText("Health: {0}", health);
    }

    public void SetScoreText(int score)
    {
        scoreText.SetText("Score: {0}", score);
    }

}
