using UnityEngine;
using TMPro; // ? Importante

public class CoinUI : MonoBehaviour
{
    public TMP_Text coinText; // Asigna desde el inspector

    void Start()
    {
        UpdateUI();
    }

    void Update()
    {
        if (SaveManager.Instance != null && coinText != null)
        {
            int coins = SaveManager.Instance.CurrentProgress.coins;
            coinText.text = "Coins: " + coins;
        }
        else if (coinText != null)
        {
            int coins = PlayerPrefs.GetInt("coins", 0);
            coinText.text = "Coins: " + coins;
        }
    }

    public void UpdateUI()
    {
        if (SaveManager.Instance != null && coinText != null)
            coinText.text = "Coins: " + SaveManager.Instance.CurrentProgress.coins;
    }
}

