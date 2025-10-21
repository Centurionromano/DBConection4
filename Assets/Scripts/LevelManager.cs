using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    [Header("Referencias del jugador")]
    public Transform John; // Arrastra a John desde el inspector

    [Header("Configuración de niveles")]
    public float levelDividerX = 0f; // Coordenada X que separa el nivel 1 del nivel 2
    public TMP_Text levelText; // Arrastra el texto que mostrará el nivel

    [Header("Zona de victoria")]
    public Transform winZone; // Punto o área que marca la victoria
    public float winRadius = 0.5f; // Radio de detección para ganar

    private bool hasWon = false;

    void Update()
    {
        if (John == null || levelText == null) return;

        // 🚫 Si ya ganó, no cambiar el texto ni hacer más comprobaciones
        if (hasWon) return;

        // 🔹 Detectar si está en nivel 1 o 2
        if (John.position.x < levelDividerX)
            levelText.text = "Nivel 1";
        else
            levelText.text = "Nivel 2";

        // 🔹 Detectar si llegó al área de victoria
        if (!hasWon && Vector2.Distance(John.position, winZone.position) < winRadius)
        {
            hasWon = true;
            StartCoroutine(WinGame());
        }
    }

    private System.Collections.IEnumerator WinGame()
    {
        // 🔹 Mostrar mensaje de victoria grande y centrado
        levelText.text = "¡GANASTE!";
        levelText.fontSize = 40; // Hace el texto más grande temporalmente
        levelText.alignment = TextAlignmentOptions.Center;

        // 🔹 Esperar 3 segundos antes de reiniciar el juego
        yield return new WaitForSeconds(3f);

        // 🔹 Reiniciar todo el progreso guardado
        if (SaveManager.Instance != null)
        {
            PlayerPrefs.DeleteKey("saveData"); // Borra todo el progreso
            SaveManager.Instance.CurrentProgress = new PlayerProgress(); // Reinicia las listas
            SaveManager.Instance.SaveData();
        }

        // 🔹 Reiniciar variables del jugador
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();

        // 🔹 Reiniciar la escena desde cero
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }




    // 🔹 Dibuja un círculo en el editor para visualizar el área de victoria
    private void OnDrawGizmosSelected()
    {
        if (winZone != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(winZone.position, winRadius);
        }
    }
}

