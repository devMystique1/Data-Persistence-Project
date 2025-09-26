using System.IO;
using UnityEditor.Overlays;
using UnityEngine;
using UnityEngine.UI;

public class DataManager : MonoBehaviour
{
    public static DataManager Instance;

    [Header("Player Data")]
    public string playerName; // This will store the input
    private string savePath;
    public int highScore;

    private void Awake()
    {
        // Make sure this object persists across scenes
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            savePath = Path.Combine(Application.persistentDataPath, "playerData.json");
            LoadPlayerData();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // This function will be called from the TMP InputField event to save the player's name
    [System.Serializable]
    public class PlayerData
    {
        public string playerName;
        public int highScore;
    }

    // This is the function you hook to TMP InputField
    public void SavePlayerName(string nameInput)
    {
        playerName = nameInput;
        SavePlayerData(); // <-- Auto save here

        // Prevent accidental overwrite with empty/whitespace input
        if (string.IsNullOrWhiteSpace(nameInput))
        {
            Debug.Log("SavePlayerName called with empty input. Ignoring to avoid overwriting saved name.");
            return;
        }
    }
   

    public void SaveHighScore(int newScore)
    {
        if (newScore > highScore)
        {
            highScore = newScore;
            SavePlayerData(); // Auto save
            Debug.Log("New high score saved: " + highScore);
        }
        else
        {
            Debug.Log("Score " + newScore + " is lower than current high score: " + highScore);
        }
    }

    public void SavePlayerData()
    {
        PlayerData data = new PlayerData();
        data.playerName = playerName;
        data.highScore = highScore;   // Save high score too

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(savePath, json);

        Debug.Log("Player data saved: " + playerName + " | High Score: " + highScore);
    }

    public void LoadPlayerData()
    {
        if (File.Exists(savePath))
        {
            string json = File.ReadAllText(savePath);
            PlayerData data = JsonUtility.FromJson<PlayerData>(json);

            playerName = data.playerName;
            highScore = data.highScore;   // Load high score too

            Debug.Log("Player data loaded: " + playerName + " | High Score: " + highScore);
        }
        else
        {
            Debug.LogWarning("No save file found at: " + savePath);
        }
    }

}
