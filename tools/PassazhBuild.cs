using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using TarkovSDK.Editor;

public static class PassazhBuild
{
    const string Folder = "Assets/Maps/passazh/";
    const string ScenePath = Folder + "passazh.unity";

    public static void Build()
    {
        if (!Application.isBatchMode || Application.unityVersion != "2022.3.43f1")
            throw new InvalidOperationException("Run the build script with Unity 2022.3.43f1.");
        // Opening a scene unloads unreferenced ScriptableObjects, including the map definition.
        var scene = EditorSceneManager.OpenScene(ScenePath);
        PassazhContacts.Apply(scene);
        var def = AssetDatabase.LoadAssetAtPath<TarkovMapDefinition>(Folder + "passazh.asset");
        if (!def || def.MapId != "passazh" || def.Scenes.Count != 1 ||
            AssetDatabase.GetAssetPath(def.Scenes[0]) != ScenePath)
            throw new InvalidOperationException("Invalid Passazh map definition.");

        var objects = scene.GetRootGameObjects().SelectMany(
            root => root.GetComponentsInChildren<Transform>(true)).ToArray();
        int missing = objects.Sum(t => GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject));
        int nav = NavMesh.CalculateTriangulation().indices.Length / 3;
        int lights = LightmapSettings.lightmaps.Length;
        Debug.Log($"PASSAZH CHECK objects={objects.Length} missing={missing} nav={nav} lightmaps={lights}");
        if (missing > 0 || nav == 0 || lights == 0)
            throw new InvalidOperationException("Incomplete scene. Check the Unity import log.");

        def.OutputFolder = Path.GetFullPath(Path.Combine(Application.dataPath, "../../bundles"));
        def.DeployToGame = false;
        def.CreatePackage = false;
        // The SDK prompts to save dirty scenes. In batch mode this copy is disposable.
        EditorUtility.SetDirty(def);
        AssetDatabase.SaveAssets();
        if (scene.isDirty && !EditorSceneManager.SaveScene(scene))
            throw new InvalidOperationException("Could not save the working copy.");
        if (!TarkovMapBuilder.Build(def)) throw new InvalidOperationException("SDK build failed.");
        Debug.Log("PASSAZH 0.5.1 BUILT");
    }
}
