using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace ProjectClover.Tests
{
    public class VillageAssetTests
    {
        const string Root="Assets/ProjectClover/Art/";
        [TestCase("FlowersWhite", 800)]
        [TestCase("BushRose", 1200)]
        [TestCase("TreeGreen", 5000)]
        [TestCase("TreeBlossom", 7000)]
        [TestCase("Bridge", 6000)]
        public void RepeatedAssetsStayWithinGeometryBudgets(string name,int budget)
        {
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(Root+"Prefabs/"+name+".prefab");
            Assert.That(prefab,Is.Not.Null);
            var lod=prefab.GetComponent<LODGroup>();Assert.That(lod,Is.Not.Null);
            var levels=lod.GetLODs();Assert.That(levels.Length,Is.GreaterThanOrEqualTo(2));
            var near=levels[0].renderers[0].GetComponent<MeshFilter>().sharedMesh;
            var far=levels[1].renderers[0].GetComponent<MeshFilter>().sharedMesh;
            Assert.That(near.triangles.Length/3,Is.InRange(1,budget));
            Assert.That(far.triangles.Length,Is.LessThan(near.triangles.Length));
            Assert.That(near.colors.Length,Is.EqualTo(near.vertexCount),"Palette colors must survive asset generation.");
        }
        [Test]
        public void BlenderRabbitHasSkinExpressionsAndAnimationLibrary()
        {
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(Root+"Prefabs/RabbitRigged.prefab");
            Assert.That(prefab,Is.Not.Null);
            var skins=prefab.GetComponentsInChildren<SkinnedMeshRenderer>();
            Assert.That(skins.Length,Is.InRange(1,3));
            Assert.That(skins.Sum(s=>s.sharedMesh.triangles.Length/3),Is.LessThanOrEqualTo(15000));
            Assert.That(skins.Any(s=>s.sharedMesh.blendShapeCount>=6),Is.True);
            Assert.That(skins.All(s=>s.bones.Length>0),Is.True);
            var controller=prefab.GetComponent<Animator>().runtimeAnimatorController;
            foreach(var clip in new[]{"Idle","Walk","Run","Wave","Collect","Interact"})
                Assert.That(controller.animationClips.Any(c=>c.name==clip),Is.True,$"Missing {clip} animation.");
        }
        [Test]
        public void StorybookShaderCompilesWithoutErrors()
        {
            var shader=Shader.Find("Project Clover/Storybook");
            Assert.That(shader,Is.Not.Null);Assert.That(ShaderUtil.ShaderHasError(shader),Is.False);
        }
    }
}
