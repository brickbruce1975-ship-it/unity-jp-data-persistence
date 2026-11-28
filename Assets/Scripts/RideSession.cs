using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Main ride scene: shows the rider name carried from the menu and
/// tracks a score. Beating the saved best writes a new JSON record.
/// </summary>
public class RideSession : MonoBehaviour
{
    const int MenuSceneIndex = 0;

    int currentScore;
    bool rideOver;
    string status = "";

    void Start()
    {
        currentScore = 0;
        rideOver = false;
        status = "";
    }

    void Update()
    {
        if (rideOver)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            currentScore += 10;
        }
    }

    public void EndRide()
    {
        if (rideOver)
        {
            return;
        }

        rideOver = true;
        var main = MainManager.Instance;
        if (main == null)
        {
            status = "MainManager is missing (open from the Menu scene so the singleton is created).";
            return;
        }

        var name = string.IsNullOrEmpty(main.PlayerName) ? "Rider" : main.PlayerName;
        if (main.TryRecordScore(currentScore, name))
        {
            status = $"New best: {main.BestScore} — {main.BestScoreName}";
        }
        else
        {
            status = $"Score {currentScore}. Best remains {main.BestScore} — {main.BestScoreName}";
        }
    }

    public void BackToMenu()
    {
        if (SceneManager.sceneCountInBuildSettings > MenuSceneIndex)
        {
            SceneManager.LoadScene(MenuSceneIndex);
        }
    }

    void OnGUI()
    {
        const int width = 420;
        var x = (Screen.width - width) / 2;
        GUILayout.BeginArea(new Rect(x, 80, width, 480));

        var main = MainManager.Instance;
        var rider = main != null && !string.IsNullOrEmpty(main.PlayerName)
            ? main.PlayerName
            : "(no name — start from the Menu scene)";
        var best = main != null && main.BestScore > 0
            ? $"Best: {main.BestScore} — {main.BestScoreName}"
            : "Best: no score saved yet";

        GUILayout.Label($"Rider: {rider}    Score: {currentScore}");
        GUILayout.Label(best);
        GUILayout.Label("Press Space for +10 points, then end the ride to store a new best.");

        GUILayout.Space(8);
        if (!rideOver && GUILayout.Button("End ride"))
        {
            EndRide();
        }

        if (GUILayout.Button("Back to menu"))
        {
            BackToMenu();
        }

        if (!string.IsNullOrEmpty(status))
        {
            GUILayout.Label(status);
        }

        GUILayout.EndArea();
    }
}
