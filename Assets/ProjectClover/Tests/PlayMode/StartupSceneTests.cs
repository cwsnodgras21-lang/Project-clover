using System.Collections;
using System.Linq;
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
            var load = SceneManager.LoadSceneAsync("Assets/Scenes/CloverVillage.unity", LoadSceneMode.Single);
            Assert.That(load, Is.Not.Null);
            yield return load;
            yield return null;
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("CloverVillage"));
            Assert.That(Camera.main, Is.Not.Null);
            Assert.That(Camera.main.isActiveAndEnabled, Is.True);
        }
        [UnityTest]
        public IEnumerator RabbitWalkAnimatesItsRigAtExpectedScale()
        {
            yield return SceneManager.LoadSceneAsync("Assets/Scenes/CloverVillage.unity", LoadSceneMode.Single);
            yield return null;
            var animator=Object.FindFirstObjectByType<Animator>();
            Assert.That(animator,Is.Not.Null);
            var foot=animator.GetComponentsInChildren<Transform>().First(t=>t.name=="Foot.L");
            animator.Play("Walk",0,0);animator.Update(0);
            var rest=foot.localRotation;
            animator.Update(.23f);
            Assert.That(Quaternion.Angle(rest,foot.localRotation),Is.GreaterThan(1),"Walk must deform the rig, not merely exist as a named take.");
            var skins=animator.GetComponentsInChildren<SkinnedMeshRenderer>();
            var bounds=skins[0].bounds;foreach(var skin in skins)bounds.Encapsulate(skin.bounds);
            Assert.That(bounds.size.y,Is.InRange(1.8f,3.5f),"FBX import must preserve the authored meter scale.");
        }
        [UnityTest]
        public IEnumerator VillageLoopHasMovementAndFiveCollectibles()
        {
            yield return SceneManager.LoadSceneAsync("Assets/Scenes/CloverVillage.unity",LoadSceneMode.Single);
            yield return null;
            var player=Object.FindFirstObjectByType<ProjectClover.CloverPlayerController>();
            Assert.That(player,Is.Not.Null);
            Assert.That(Object.FindObjectsByType<ProjectClover.CloverCollectible>(FindObjectsSortMode.None).Length,Is.EqualTo(5));
            Assert.That(Object.FindFirstObjectByType<ProjectClover.CloverVillageHUD>(),Is.Not.Null);
            var start=player.transform.position;
            player.Move(Vector2.right,.25f);
            Assert.That(Vector3.Distance(start,player.transform.position),Is.GreaterThan(.5f));
        }
    }
}
