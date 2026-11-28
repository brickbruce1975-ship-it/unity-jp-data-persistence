using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Creates MainManager and the scene UI handler if the open scene has
/// no pre-wired objects. This is a code submission; the Unity Editor
/// was not available on the authoring machine, so components are
/// attached at runtime instead of in the Inspector.
/// </summary>
public static class GameBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void AfterSceneLoad()
    {
        if (MainManager.Instance == null && Object.FindFirstObjectByType<MainManager>() == null)
        {
            var go = new GameObject("MainManager");
            go.AddComponent<MainManager>();
        }

        var scene = SceneManager.GetActiveScene();
        var isMenu = scene.name == "Menu" || scene.buildIndex == 0;
        var isMain = scene.name == "Main" || scene.buildIndex == 1;

        if (isMenu && Object.FindFirstObjectByType<MenuUIHandler>() == null)
        {
            var go = new GameObject("MenuUIHandler");
            go.AddComponent<MenuUIHandler>();
        }

        if (isMain && Object.FindFirstObjectByType<RideSession>() == null)
        {
            var go = new GameObject("RideSession");
            go.AddComponent<RideSession>();
        }
    }
}
