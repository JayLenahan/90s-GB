using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using PocketWilds;

public static class ProjectSetup
{
    public static void Create()
    {
        System.IO.Directory.CreateDirectory("Assets/Scenes");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        new GameObject("Pocket Wilds").AddComponent<PocketGame>();
        var camera = new GameObject("Camera").AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color32(15, 56, 15, 255);
        camera.orthographic = true;
        camera.transform.position = new Vector3(0, 0, -10);
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Main.unity");
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Scenes/Main.unity", true) };
        PlayerSettings.companyName = "JayLenahan";
        PlayerSettings.productName = "Pocket Wilds";
        PlayerSettings.defaultScreenWidth = 960;
        PlayerSettings.defaultScreenHeight = 864;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        AssetDatabase.SaveAssets();
        Debug.Log("POCKET_WILDS_SETUP_OK");
    }

    public static void Build()
    {
        Validate();
        var report = BuildPipeline.BuildPlayer(new[] { "Assets/Scenes/Main.unity" }, "Builds/PocketWilds.app", BuildTarget.StandaloneOSX, BuildOptions.Development);
        if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded) throw new System.Exception("Build failed");
    }

    public static void Validate()
    {
        var creature = new Creature("Spriglet", 5);
        creature.hp = 1;
        creature.Reward(40);
        if (creature.level != 6 || creature.hp != creature.MaxHp || creature.xp != 0)
            throw new System.Exception("Level growth failed");
        var state = new GameState();
        state.party.Add(creature);
        var roundTrip = JsonUtility.FromJson<GameState>(JsonUtility.ToJson(state));
        if (roundTrip.party.Count != 1 || roundTrip.party[0].level != 6 || roundTrip.capsules != 10)
            throw new System.Exception("Save round trip failed");
        RegionValidation.Run();
        Debug.Log("POCKET_WILDS_VALIDATION_OK");
    }
}
