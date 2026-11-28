using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Start-menu scene: rider name entry, start, exit, and debug save/load.
/// </summary>
public class MenuUIHandler : MonoBehaviour
{
    const int MainSceneIndex = 1;

    string nameDraft = "";
    string status = "";

    void Start()
    {
        if (MainManager.Instance != null && !string.IsNullOrEmpty(MainManager.Instance.PlayerName))
        {
            nameDraft = MainManager.Instance.PlayerName;
        }
    }

    public void StartNew()
    {
        if (MainManager.Instance == null)
        {
            status = "MainManager is missing.";
            return;
        }

        MainManager.Instance.PlayerName = string.IsNullOrWhiteSpace(nameDraft)
            ? "Rider"
            : nameDraft.Trim();

        if (SceneManager.sceneCountInBuildSettings > MainSceneIndex)
        {
            SceneManager.LoadScene(MainSceneIndex);
        }
        else
        {
            status = "Add Menu (index 0) and Main (index 1) to File > Build Settings.";
        }
    }

    public void Exit()
    {
        if (MainManager.Instance != null)
        {
            MainManager.Instance.SaveBestScore();
        }

#if UNITY_EDITOR
        UnityEditor.EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }

    public void DebugSave()
    {
        if (MainManager.Instance == null)
        {
            return;
        }

        MainManager.Instance.SaveBestScore();
        status = "Saved to persistentDataPath.";
    }

    public void DebugLoad()
    {
        if (MainManager.Instance == null)
        {
            return;
        }

        MainManager.Instance.LoadBestScore();
        status = "Loaded from disk.";
    }

    void OnGUI()
    {
        const int width = 420;
        var x = (Screen.width - width) / 2;
        GUILayout.BeginArea(new Rect(x, 80, width, 480));
        GUILayout.Label("The Orbit — Best Ride");
        GUILayout.Label("Enter a rider name, then start. The name is kept in MainManager for the ride scene. The best score is written to JSON and reloaded the next time the app launches.");

        GUILayout.Space(12);
        GUILayout.Label("Rider name");
        nameDraft = GUILayout.TextField(nameDraft, 24);

        var best = MainManager.Instance != null
            ? FormatBest(MainManager.Instance)
            : "Best: —";
        GUILayout.Label(best);

        GUILayout.Space(8);
        if (GUILayout.Button("Start ride"))
        {
            StartNew();
        }

        if (GUILayout.Button("Exit"))
        {
            Exit();
        }

        GUILayout.Space(16);
        GUILayout.Label("Debug (lesson: test the save round-trip without quitting)");
        if (GUILayout.Button("Save now"))
        {
            DebugSave();
        }

        if (GUILayout.Button("Load now"))
        {
            DebugLoad();
        }

        if (!string.IsNullOrEmpty(status))
        {
            GUILayout.Label(status);
        }

        GUILayout.EndArea();
    }

    static string FormatBest(MainManager main)
    {
        if (main.BestScore <= 0 || string.IsNullOrEmpty(main.BestScoreName))
        {
            return "Best: no score saved yet";
        }

        return $"Best: {main.BestScore} — {main.BestScoreName}";
    }
}
