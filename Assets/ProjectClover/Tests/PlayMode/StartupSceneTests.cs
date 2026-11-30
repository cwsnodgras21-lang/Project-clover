using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace ProjectClover.Tests
{
    public class StartupSceneTests
    {
        [UnityTest]
        public IEnumerator StartupSceneLoadsWithAnActiveCamera()
        {
            var load = SceneManager.LoadSceneAsync("Assets/Scenes/SampleScene.unity", LoadSceneMode.Single);
            Assert.That(load, Is.Not.Null);
            yield return load;
            yield return null;
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("SampleScene"));
            Assert.That(Camera.main, Is.Not.Null);
            Assert.That(Camera.main.isActiveAndEnabled, Is.True);
        }
    }
}
