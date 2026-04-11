#if UNITY_EDITOR
using System;
using System.IO;
using PrimitiveKnight.Core;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace PrimitiveKnight.Editor
{
    public static class BuildScript
    {
        private const string GeneratedScenePath = "Assets/Scenes/GeneratedMain.unity";

        public static void BuildWindows()
        {
            Build(BuildTarget.StandaloneWindows64, "Builds/Windows/PrimitiveKnight.exe");
        }

        public static void BuildLinux()
        {
            Build(BuildTarget.StandaloneLinux64, "Builds/Linux/PrimitiveKnight.x86_64");
        }

        public static void BuildMac()
        {
            Build(BuildTarget.StandaloneOSX, "Builds/macOS/PrimitiveKnight.app");
        }

        private static void Build(BuildTarget target, string locationPathName)
        {
            EnsureGeneratedSceneExists();

            var buildOptions = new BuildPlayerOptions
            {
                scenes = new[] { GeneratedScenePath },
                target = target,
                locationPathName = locationPathName,
                options = BuildOptions.None
            };

            Directory.CreateDirectory(Path.GetDirectoryName(locationPathName) ?? "Builds");
            var report = BuildPipeline.BuildPlayer(buildOptions);
            var summary = report.summary;

            Debug.Log($"Build finished: {summary.result}, output: {locationPathName}, size: {summary.totalSize} bytes");

            if (summary.result != BuildResult.Succeeded)
            {
                throw new Exception($"Build failed with result: {summary.result}");
            }
        }

        private static void EnsureGeneratedSceneExists()
        {
            Directory.CreateDirectory("Assets/Scenes");

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var bootstrapGo = new GameObject("Bootstrap");
            bootstrapGo.AddComponent<GameBootstrap>();

            EditorSceneManager.SaveScene(scene, GeneratedScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
    }
}
#endif
