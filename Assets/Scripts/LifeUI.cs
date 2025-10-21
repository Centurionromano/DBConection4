using UnityEngine;
using TMPro;

public class LifeUI : MonoBehaviour
{
    public TMP_Text lifeText;

    void Start()
    {
        UpdateUI();
    }

    public void UpdateUI()
    {
        if (lifeText != null)
        {
            int lives = 5;
            if (SaveManager.Instance != null)
                lives = SaveManager.Instance.CurrentProgress.lives;
            else
                lives = PlayerPrefs.GetInt("lives", 5);

            lifeText.text = "Lives: " + lives;
        }
    }
}
