using System.Collections.Generic;
using BeyondTheSilence.EditorTools;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BeyondTheSilence.Tests
{
    public sealed class ProjectValidatorTests
    {
        private sealed class StableIdFixture : ScriptableObject
        {
            public string stableId;
        }

        [Test]
        public void CurrentProjectPassesWithoutChangingTheOpenSceneSetup()
        {
            var setup = EditorSceneManager.GetSceneManagerSetup();
            var activeScene = SceneManager.GetActiveScene();

            Assert.That(ProjectValidator.Validate(), Is.Empty);

            var after = EditorSceneManager.GetSceneManagerSetup();
            Assert.That(after.Length, Is.EqualTo(setup.Length));
            for (var index = 0; index < setup.Length; index++)
            {
                Assert.That(after[index].path, Is.EqualTo(setup[index].path));
                Assert.That(after[index].isLoaded, Is.EqualTo(setup[index].isLoaded));
                Assert.That(after[index].isActive, Is.EqualTo(setup[index].isActive));
            }
            Assert.That(SceneManager.GetActiveScene(), Is.EqualTo(activeScene));
        }

        [TestCase("", "empty or untrimmed stableId")]
        [TestCase(" checkpoint_02 ", "empty or untrimmed stableId")]
        [TestCase("checkpoint_01", "Duplicate stableId 'checkpoint_01'")]
        [TestCase("checkpoint_02", null)]
        public void StableIdDiagnosticsIdentifyTheLocation(string candidate, string expectedDiagnostic)
        {
            var asset = ScriptableObject.CreateInstance<StableIdFixture>();
            try
            {
                var ids = new Dictionary<string, string> { ["checkpoint_01"] = "original asset" };
                var issues = new List<string>();
                asset.stableId = candidate;

                ProjectValidator.CheckStableId(asset, "candidate asset", ids, issues);

                if (expectedDiagnostic == null)
                {
                    Assert.That(issues, Is.Empty);
                    Assert.That(ids[candidate], Is.EqualTo("candidate asset"));
                    return;
                }

                Assert.That(issues, Has.Count.EqualTo(1));
                Assert.That(issues[0], Does.Contain(expectedDiagnostic).And.Contain("candidate asset"));
                Assert.That(ids, Has.Count.EqualTo(1));
                if (candidate == "checkpoint_01")
                    Assert.That(issues[0], Does.Contain("original asset"));
            }
            finally
            {
                Object.DestroyImmediate(asset);
            }
        }
    }
}
