using System.IO;
using UnityEngine;

/// <summary>
/// Cross-scene and cross-session state for the Junior Programmer
/// data-persistence submission. Scene state lives on this singleton;
/// session state is a JSON file under Application.persistentDataPath.
/// </summary>
public class MainManager : MonoBehaviour
{
    // ENCAPSULATION: a public Instance field can be nulled by other
    // scripts (Unity Learn encapsulation lesson). A private setter
    // stops that assignment at compile time.
    public static MainManager Instance { get; private set; }

    public string PlayerName;

    // ENCAPSULATION: reject a negative best score.
    int bestScore;
    public int BestScore
    {
        get => bestScore;
        set
        {
            if (value < 0)
            {
                Debug.LogError("BestScore cannot be negative.");
                return;
            }
            bestScore = value;
        }
    }

    public string BestScoreName;

    const string SaveFileName = "savefile.json";

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        LoadBestScore();
    }

    string SavePath => Path.Combine(Application.persistentDataPath, SaveFileName);

    [System.Serializable]
    class SaveData
    {
        public string BestScoreName;
        public int BestScore;
    }

    public void SaveBestScore()
    {
        var data = new SaveData
        {
            BestScoreName = BestScoreName,
            BestScore = BestScore
        };
        File.WriteAllText(SavePath, JsonUtility.ToJson(data));
    }

    public void LoadBestScore()
    {
        if (!File.Exists(SavePath))
        {
            return;
        }

        var data = JsonUtility.FromJson<SaveData>(File.ReadAllText(SavePath));
        if (data == null)
        {
            return;
        }

        BestScoreName = data.BestScoreName;
        BestScore = data.BestScore;
    }

    public bool TryRecordScore(int score, string playerName)
    {
        if (score <= BestScore)
        {
            return false;
        }

        BestScore = score;
        BestScoreName = playerName;
        SaveBestScore();
        return true;
    }
}
