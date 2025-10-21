using System.Collections.Generic;
using UnityEngine;
using System.Linq;

[System.Serializable]
public class PlayerProgress
{
    public int coins;
    public int level1Completed;
    public int level2Completed;
    public int lives = 5; // Número de vidas iniciales

    //Posición del jugador

    public float positionX;
    public float positionY;


    // 🔹 NUEVO: listas para guardar qué objetos ya se recogieron o eliminaron
    public List<string> collectedCoins = new List<string>();
    public List<string> defeatedEnemies = new List<string>();
}

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;

    public PlayerProgress CurrentProgress = new PlayerProgress();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadData();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // 🔹 Añadir monedas al progreso actual
    public void AddCoins(int amount)
    {
        CurrentProgress.coins += amount;
        SaveData();
        Debug.Log("Monedas totales: " + CurrentProgress.coins);
    }

    // 🔹 Perder vidas
    public void LoseLife(int amount = 1)
    {
        CurrentProgress.lives -= amount;
        if (CurrentProgress.lives < 0) CurrentProgress.lives = 0;
        SaveData();
        Debug.Log("Vidas restantes: " + CurrentProgress.lives);
    }

    // 🔹 Ganar vidas
    public void GainLife(int amount = 1)
    {
        CurrentProgress.lives += amount;
        SaveData();
        Debug.Log("Vidas: " + CurrentProgress.lives);
    }

    // 🔹 Guardar la posición actual del jugador
    public void SavePlayerPosition(Vector2 position)
    {
        CurrentProgress.positionX = position.x;
        CurrentProgress.positionY = position.y;
        SaveData();
    }

    // 🔹 Obtener la posición guardada
    public Vector2 GetSavedPlayerPosition()
    {
        return new Vector2(CurrentProgress.positionX, CurrentProgress.positionY);
    }



    // 🔹 NUEVO: Registrar monedas recogidas
    public void RegisterCollectedCoin(string coinID)
    {
        if (!CurrentProgress.collectedCoins.Contains(coinID))
        {
            CurrentProgress.collectedCoins.Add(coinID);
            SaveData();
        }
    }

    // 🔹 NUEVO: Registrar enemigos derrotados
    public void RegisterDefeatedEnemy(string enemyID)
    {
        if (!CurrentProgress.defeatedEnemies.Contains(enemyID))
        {
            CurrentProgress.defeatedEnemies.Add(enemyID);
            SaveData();
        }
    }

    // 🔹 Reiniciar progreso parcial (cuando vidas = 0)
    public void ResetLevelProgress()
    {
        CurrentProgress.collectedCoins.Clear();
        CurrentProgress.defeatedEnemies.Clear();
        SaveData();
    }

    // 🔹 Guardar todo el progreso en PlayerPrefs como JSON
    public void SaveData()
    {
        string json = JsonUtility.ToJson(CurrentProgress);
        PlayerPrefs.SetString("saveData", json);
        PlayerPrefs.Save();
    }

    // 🔹 Cargar los datos desde PlayerPrefs
    public void LoadData()
    {
        string json = PlayerPrefs.GetString("saveData", "");
        if (!string.IsNullOrEmpty(json))
        {
            CurrentProgress = JsonUtility.FromJson<PlayerProgress>(json);
        }
        else
        {
            CurrentProgress = new PlayerProgress();
        }
    }
}

