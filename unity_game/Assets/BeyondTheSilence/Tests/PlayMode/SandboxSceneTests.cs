using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace BeyondTheSilence.Tests
{
    public sealed class SandboxSceneTests
    {
        private const string SceneRoot = "Assets/BeyondTheSilence/Scenes/";

        [UnityTest]
        public IEnumerator BootstrapAndSandboxLoadFromTheBuildSceneList()
        {
            var bootstrap = SceneManager.LoadSceneAsync(0);
            Assert.That(bootstrap, Is.Not.Null, "Enable Bootstrap as the first build scene.");
            yield return bootstrap;
            Assert.That(SceneManager.GetActiveScene().path, Is.EqualTo(SceneRoot + "Bootstrap.unity"));

            var sandbox = SceneManager.LoadSceneAsync(SceneRoot + "Sandbox.unity");
            Assert.That(sandbox, Is.Not.Null, "Enable Sandbox in the build scene list.");
            yield return sandbox;
            yield return null;

            var scene = SceneManager.GetActiveScene();
            Assert.That(scene.path, Is.EqualTo(SceneRoot + "Sandbox.unity"));
            var roots = scene.GetRootGameObjects();
            Assert.That(Camera.main != null && Camera.main.isActiveAndEnabled && Camera.main.gameObject.scene == scene,
                Is.True, "Sandbox needs an enabled MainCamera.");
            Assert.That(roots.SelectMany(root => root.GetComponentsInChildren<Light>())
                .Any(light => light.isActiveAndEnabled && light.type == LightType.Directional),
                Is.True, "Sandbox needs an enabled directional light.");

            var floor = roots.SingleOrDefault(root => root.name == "Floor");
            Assert.That(floor, Is.Not.Null, "Sandbox needs its Floor object.");
            var renderer = floor.GetComponent<MeshRenderer>();
            Assert.That(renderer != null && renderer.enabled && floor.activeInHierarchy,
                Is.True, "Enable the Sandbox floor renderer.");
            var collider = floor.GetComponent<Collider>();
            Assert.That(collider != null && collider.enabled, Is.True, "Enable the Sandbox floor collider.");
            LogAssert.NoUnexpectedReceived();
        }
    }
}
