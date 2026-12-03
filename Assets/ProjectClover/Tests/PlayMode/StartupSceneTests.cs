using System.Collections;
using System.IO;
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
            var scale=animator.transform.lossyScale.y;
            Assert.That(scale,Is.EqualTo(ProjectClover.CloverCameraFollow.CharacterScale).Within(.01f));
            Assert.That(bounds.size.y/scale,Is.InRange(1.8f,3.5f),"FBX import must preserve the authored meter scale.");
            Assert.That(bounds.size.y,Is.LessThan(2f),"The rabbit must be shorter than the cottage door.");
        }
        [UnityTest]
        public IEnumerator VillageLoopHasMovementAndFiveCollectibles()
        {
            var savePath=Path.Combine(Application.temporaryCachePath,"project-clover-playmode-save.json");
            ProjectClover.CloverSaveSystem.UseStoragePath(savePath,true);
            yield return SceneManager.LoadSceneAsync("Assets/Scenes/CloverVillage.unity",LoadSceneMode.Single);
            yield return null;
            var player=Object.FindFirstObjectByType<ProjectClover.CloverPlayerController>();
            Assert.That(player,Is.Not.Null);
            var pickups=Object.FindObjectsByType<ProjectClover.CloverCollectible>(FindObjectsSortMode.None);
            Assert.That(pickups.Count(item=>item.collectibleId.StartsWith("village-clover-")),Is.EqualTo(5));
            Assert.That(pickups.Count(item=>item.collectibleId.StartsWith("village-berry-")),Is.EqualTo(3));
            var gate=Object.FindFirstObjectByType<ProjectClover.CloverGate>();Assert.That(gate,Is.Not.Null);Assert.That(gate.IsOpen,Is.False);Assert.That(gate.worldId,Is.EqualTo(ProjectClover.CloverErrands.WorldId));
            var pip=Object.FindFirstObjectByType<ProjectClover.CloverNeighbor>();Assert.That(pip,Is.Not.Null);
            var hud=Object.FindFirstObjectByType<ProjectClover.CloverVillageHUD>();var shopkeeper=Object.FindFirstObjectByType<ProjectClover.CloverShopkeeper>();
            Assert.That(hud,Is.Not.Null);Assert.That(shopkeeper,Is.Not.Null);
            var pause=Object.FindFirstObjectByType<ProjectClover.CloverPauseMenu>();Assert.That(pause,Is.Not.Null);pause.SetPaused(true);Assert.That(Time.timeScale,Is.Zero);pause.SetPaused(false);Assert.That(Time.timeScale,Is.EqualTo(1));
            var chrome=Object.FindFirstObjectByType<ProjectClover.CloverPhoneChrome>();Assert.That(chrome,Is.Not.Null);chrome.Open("Shop");Assert.That(chrome.IsOpen,Is.True);Assert.That(ProjectClover.CloverPhoneChrome.BlocksPlay,Is.True);chrome.Close();Assert.That(ProjectClover.CloverPhoneChrome.BlocksPlay,Is.False);
            shopkeeper.Interact();Assert.That(hud.QuestAccepted,Is.True);
            for(int i=0;i<5;i++){ProjectClover.CloverSaveSystem.MarkCollected($"village-clover-{i+1}");hud.RegisterCollection();}
            shopkeeper.Interact();Assert.That(hud.RewardClaimed,Is.True);Assert.That(shopkeeper.rewardVisual.activeSelf,Is.True);
            ProjectClover.CloverSaveSystem.SavePlayerPosition(player.transform.position);ProjectClover.CloverSaveSystem.Reload();
            Assert.That(ProjectClover.CloverSaveSystem.Current.rewardClaimed,Is.True);Assert.That(ProjectClover.CloverSaveSystem.Current.collectedClovers.Count,Is.EqualTo(5));
            pip.Interact();Assert.That(hud.BerryQuestAccepted,Is.True);
            for(int i=0;i<3;i++){ProjectClover.CloverSaveSystem.MarkCollected($"village-berry-{i+1}");hud.RegisterBerry();}
            pip.Interact();Assert.That(hud.BerryRewardClaimed,Is.True);Assert.That(pip.rewardVisual.activeSelf,Is.True);
            ProjectClover.CloverSaveSystem.Reload();
            Assert.That(ProjectClover.CloverSaveSystem.Current.berryRewardClaimed,Is.True);Assert.That(ProjectClover.CloverSaveSystem.Current.collectedClovers.Count,Is.EqualTo(8));
            var start=player.transform.position;
            player.Move(Vector2.right,.25f);
            Assert.That(Vector3.Distance(start,player.transform.position),Is.GreaterThan(.5f));
            player.Move(Vector2.right,100f);Assert.That(player.transform.position.x,Is.InRange(-14f,34f));Assert.That(player.transform.position.z,Is.InRange(-10f,20f));
            Assert.That(Camera.main.orthographicSize,Is.EqualTo(ProjectClover.CloverCameraFollow.GameplaySize(Screen.width,Screen.height)).Within(.05f));
        }
    }
}
