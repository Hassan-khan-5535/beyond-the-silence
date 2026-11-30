using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BeyondTheSilence
{
    public static class ExportSandboxLibrary
    {
        private const string ScenePath = "Assets/BeyondTheSilence/Scenes/Sandbox.unity";

        public static void Run()
        {
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
                throw new BuildFailedException("Start Unity with -buildTarget Android.");

            var scene = EditorSceneManager.OpenScene(ScenePath);
            if (UnityEngine.Object.FindFirstObjectByType<SandboxLibraryDemo>() == null)
            {
                new GameObject("Library smoke test").AddComponent<SandboxLibraryDemo>();
                if (!EditorSceneManager.SaveScene(scene))
                    throw new BuildFailedException("Could not save the Sandbox scene.");
            }

            var output = Path.GetFullPath("Builds/SandboxLibrary");
            var previousEntry = PlayerSettings.Android.applicationEntry;
            var previousTargetSdk = PlayerSettings.Android.targetSdkVersion;
            var previousExport = EditorUserBuildSettings.exportAsGoogleAndroidProject;
            try
            {
                PlayerSettings.Android.applicationEntry = AndroidApplicationEntry.Activity;
                PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel36;
                EditorUserBuildSettings.exportAsGoogleAndroidProject = true;
                var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = new[] { ScenePath },
                    locationPathName = output,
                    target = BuildTarget.Android
                });
                if (report.summary.result != BuildResult.Succeeded)
                    throw new BuildFailedException($"Sandbox library export failed ({report.summary.totalErrors} errors).");
                Debug.Log($"Sandbox library exported to {output}");
            }
            finally
            {
                PlayerSettings.Android.applicationEntry = previousEntry;
                PlayerSettings.Android.targetSdkVersion = previousTargetSdk;
                EditorUserBuildSettings.exportAsGoogleAndroidProject = previousExport;
            }
        }
    }
}
