using UnityEngine;

public class CoinScript : MonoBehaviour
{
    public string uniqueID; // 🔹 Identificador único (ej. "Coin1", "Coin7", etc.)
    public int value = 1; // Valor de la moneda
    private bool collected = false; // Evita recoger más de una vez

    private void Start()
    {
        // 🔹 Verificar si esta moneda ya fue recogida (según el progreso guardado)
        if (SaveManager.Instance != null &&
            SaveManager.Instance.CurrentProgress.collectedCoins.Contains(uniqueID))
        {
            gameObject.SetActive(false); // 🔹 Si ya fue recogida, la ocultamos
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collected) return; // 🔹 Evita múltiples activaciones
        if (!collision.CompareTag("Player")) return;

        collected = true; // 🔹 Marca la moneda como recogida

        // 🔹 Desactiva el collider y el sprite para que "desaparezca"
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        SpriteRenderer sprite = GetComponent<SpriteRenderer>();
        if (sprite != null) sprite.enabled = false;

        // 🔹 Añade monedas y registra que fue recogida
        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.AddCoins(value);
            SaveManager.Instance.RegisterCollectedCoin(uniqueID);
            Object.FindFirstObjectByType<CoinUI>()?.UpdateUI();
        }
        else
        {
            int coins = PlayerPrefs.GetInt("coins", 0);
            PlayerPrefs.SetInt("coins", coins + value);
            PlayerPrefs.Save();
            Object.FindFirstObjectByType<CoinUI>()?.UpdateUI();
        }

        // 🔹 Reproduce el sonido y destruye la moneda después
        AudioSource audio = GetComponent<AudioSource>();
        if (audio != null && audio.clip != null)
        {
            audio.Play();
            Destroy(gameObject, audio.clip.length); // 🔹 Destruye después del sonido
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
