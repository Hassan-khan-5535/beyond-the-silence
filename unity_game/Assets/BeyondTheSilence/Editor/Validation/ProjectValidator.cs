using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;
using PackageInfo = UnityEditor.PackageManager.PackageInfo;

[assembly: InternalsVisibleTo("BeyondTheSilence.ContractTests")]

namespace BeyondTheSilence.EditorTools
{
    public static class ProjectValidator
    {
        private const string ProjectAssets = "Assets/BeyondTheSilence";
        private const string Bootstrap = ProjectAssets + "/Scenes/Bootstrap.unity";
        private const string Sandbox = ProjectAssets + "/Scenes/Sandbox.unity";
        private const string Actions = "Assets/InputSystem_Actions.inputactions";
        private const string ActionsKey = "com.unity.input.settings.actions";
        private const string UrpType = "UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset";
        private static readonly (string Name, string Version)[] RequiredPackages =
        {
            ("com.unity.ai.navigation", "2.0.16"),
            ("com.unity.inputsystem", "1.20.1"),
            ("com.unity.render-pipelines.universal", "17.3.0"),
            ("com.unity.test-framework", "1.6.0"),
            ("com.unity.ugui", "2.0.0")
        };

        [MenuItem("Tools/Beyond the Silence/Validate Project")]
        public static void RunFromMenu() => ValidateAndLog();

        [MenuItem("Tools/Beyond the Silence/Validate Project", true)]
        private static bool CanValidate() => !EditorApplication.isPlayingOrWillChangePlaymode;

        public static void RunBatch()
        {
            if (!ValidateAndLog())
                throw new BuildFailedException("Project validation failed. See the [BTS] messages in the Editor log.");
        }

        public static IReadOnlyList<string> Validate()
        {
            var issues = new List<string>();
            CheckPackages(issues);
            CheckInput(issues);
            CheckRendering(issues);
            CheckContent(issues);
            return issues;
        }

        private static bool ValidateAndLog()
        {
            var issues = Validate();
            foreach (var issue in issues)
                Debug.LogError("[BTS] " + issue);
            if (issues.Count == 0)
                Debug.Log("[BTS] Project validation passed. Scenes, inputs, scripts, stable IDs, package pins and URP were checked.");
            else
                Debug.Log($"[BTS] Project validation failed with {issues.Count} issue(s).");
            return issues.Count == 0;
        }

        private static void CheckPackages(List<string> issues)
        {
            var registered = PackageInfo.GetAllRegisteredPackages();
            foreach (var required in RequiredPackages)
            {
                var resolved = Array.Find(registered, package => package.name == required.Name);
                if (resolved == null || resolved.version != required.Version || !resolved.isDirectDependency)
                {
                    var found = resolved == null ? "missing" :
                        resolved.version + (resolved.isDirectDependency ? "" : " (transitive)");
                    issues.Add($"Package {required.Name} is {found}. Pin {required.Version} in Packages/manifest.json and resolve in Package Manager.");
                }
            }
        }

        private static void CheckInput(List<string> issues)
        {
            var settings = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset").FirstOrDefault();
            using var player = settings == null ? null : new SerializedObject(settings);
            var input = player?.FindProperty("activeInputHandler");
            if (input == null || (input.intValue != 1 && input.intValue != 2))
                issues.Add("Input System is disabled or unreadable. In Project Settings > Player > Other Settings, choose Input System Package (New) or Both and restart the Editor.");

            if (!EditorBuildSettings.TryGetConfigObject<Object>(ActionsKey, out var asset) ||
                asset == null || AssetDatabase.GetAssetPath(asset) != Actions)
            {
                issues.Add($"Project-wide input actions are missing or assigned to a different asset. Assign {Actions} in Project Settings > Input System Package.");
                return;
            }

            using var actions = new SerializedObject(asset);
            var maps = actions.FindProperty("m_ActionMaps");
            if (maps == null || maps.arraySize == 0 ||
                Enumerable.Range(0, maps.arraySize).All(index =>
                    (maps.GetArrayElementAtIndex(index).FindPropertyRelative("m_Actions")?.arraySize ?? 0) == 0))
                issues.Add($"{Actions} has no usable actions. Restore the project's input action maps and reimport the asset.");
        }

        private static void CheckRendering(List<string> issues)
        {
            CheckRenderer(GraphicsSettings.defaultRenderPipeline, "Project Settings > Graphics default pipeline", issues);
            var mobile = Array.IndexOf(QualitySettings.names, "Mobile");
            var mobilePipeline = mobile < 0 ? null : QualitySettings.GetRenderPipelineAssetAt(mobile);
            CheckRenderer(mobilePipeline, "Project Settings > Quality > Mobile pipeline", issues);

            var androidPipelines = new List<RenderPipelineAsset>();
            QualitySettings.GetAllRenderPipelineAssetsForPlatform("Android", ref androidPipelines);
            if (mobilePipeline != null && !androidPipelines.Contains(mobilePipeline))
                issues.Add("Android does not use the Mobile URP asset in any enabled quality level. Enable Mobile for Android in Project Settings > Quality.");
            foreach (var pipeline in androidPipelines.Distinct())
            {
                if (pipeline != mobilePipeline && pipeline != GraphicsSettings.defaultRenderPipeline)
                    CheckRenderer(pipeline, "Android quality pipeline " + AssetDatabase.GetAssetPath(pipeline), issues);
            }
        }

        private static void CheckRenderer(RenderPipelineAsset asset, string setting, List<string> issues)
        {
            if (asset == null || asset.GetType().FullName != UrpType)
            {
                issues.Add($"{setting} must reference a Universal Render Pipeline asset. Assign the appropriate asset from Assets/Settings.");
                return;
            }

            using var serialized = new SerializedObject(asset);
            var renderers = serialized.FindProperty("m_RendererDataList");
            var index = serialized.FindProperty("m_DefaultRendererIndex")?.intValue ?? -1;
            if (renderers == null || index < 0 || index >= renderers.arraySize ||
                renderers.GetArrayElementAtIndex(index).objectReferenceValue == null)
                issues.Add($"{AssetDatabase.GetAssetPath(asset)} has no valid default renderer. Assign Renderer Data and set the default index in its Inspector.");
        }

        private static void CheckContent(List<string> issues)
        {
            var enabled = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray();
            if (enabled.FirstOrDefault() != Bootstrap)
                issues.Add($"Enable {Bootstrap} as the first scene in File > Build Profiles > Scene List.");
            if (!enabled.Contains(Sandbox))
                issues.Add($"Enable {Sandbox} in File > Build Profiles > Scene List.");

            var stableIds = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var path in FindAssets("t:Scene").Concat(enabled).Append(Bootstrap).Append(Sandbox).Distinct())
            {
                if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) == null)
                {
                    issues.Add($"Scene asset {path} is missing. Restore the .unity file and its .meta, or correct its Build Profiles entry.");
                    continue;
                }

                var scene = EditorSceneManager.OpenPreviewScene(path);
                if (!scene.IsValid())
                {
                    issues.Add($"Could not open {path} for validation. Open the scene in the Editor and resolve its load errors.");
                    continue;
                }
                try
                {
                    foreach (var root in scene.GetRootGameObjects())
                        CheckHierarchy(root, path, stableIds, issues);
                }
                finally
                {
                    EditorSceneManager.ClosePreviewScene(scene);
                }
            }

            foreach (var path in FindAssets("t:Prefab"))
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (prefab == null)
                    issues.Add($"Could not load prefab {path}. Open the prefab and check its import errors.");
                else
                    CheckHierarchy(prefab, path, null, issues);
            }

            foreach (var path in FindAssets("t:ScriptableObject"))
            {
                foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(path).OfType<ScriptableObject>())
                    CheckStableId(asset, $"{path} / {asset.name}", stableIds, issues);
            }
        }

        private static IEnumerable<string> FindAssets(string query) =>
            AssetDatabase.FindAssets(query, new[] { ProjectAssets }).Select(AssetDatabase.GUIDToAssetPath)
                .Distinct().OrderBy(path => path, StringComparer.Ordinal);

        private static void CheckHierarchy(GameObject root, string assetPath, Dictionary<string, string> stableIds,
            List<string> issues)
        {
            foreach (var item in root.GetComponentsInChildren<Transform>(true))
            {
                var target = item.gameObject;
                var missing = GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(target);
                if (missing == 0 && stableIds == null)
                    continue;
                var location = assetPath + " / " + HierarchyPath(item);
                if (missing > 0)
                    issues.Add($"{location} has {missing} missing script component(s). Restore the script and its original .meta, or repair the component in the Inspector.");
                if (stableIds == null)
                    continue;
                foreach (var component in target.GetComponents<MonoBehaviour>())
                {
                    if (component != null)
                        CheckStableId(component, location + " (" + component.GetType().Name + ")", stableIds, issues);
                }
            }
        }

        private static string HierarchyPath(Transform item)
        {
            var names = new Stack<string>();
            for (var parent = item; parent != null; parent = parent.parent)
                names.Push($"{parent.name}[{parent.GetSiblingIndex()}]");
            return string.Join("/", names);
        }

        internal static void CheckStableId(Object target, string location, Dictionary<string, string> ids,
            List<string> issues)
        {
            using var serialized = new SerializedObject(target);
            var property = serialized.FindProperty("stableId");
            if (property == null || property.propertyType != SerializedPropertyType.String)
                return;
            var id = property.stringValue;
            if (string.IsNullOrWhiteSpace(id) || id.Trim() != id)
                issues.Add($"{location} has an empty or untrimmed stableId. Assign a nonempty ID without surrounding whitespace.");
            else if (!ids.TryAdd(id, location))
                issues.Add($"Duplicate stableId '{id}' at {location} and {ids[id]}. Keep the existing canonical ID and assign a new ID to the duplicate.");
        }
    }
}
