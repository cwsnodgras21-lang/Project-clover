using NUnit.Framework;
using ProjectClover.Editor;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.Rendering;

namespace ProjectClover.Tests
{
    public class ProjectSetupTests
    {
        [Test]
        public void ProjectCompilesAndBuildScenesExist()
        {
            Assert.DoesNotThrow(ProjectAutomation.ValidateCompilation);
        }

        [Test]
        public void IPhoneUsesIL2CPP()
        {
            Assert.That(PlayerSettings.GetScriptingBackend(NamedBuildTarget.iOS), Is.EqualTo(ScriptingImplementation.IL2CPP));
            Assert.That(PlayerSettings.iOS.targetDevice, Is.EqualTo(iOSTargetDevice.iPhoneOnly));
        }

        [Test]
        public void MobileRenderPipelineIsAvailable()
        {
            var pipeline = AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>("Assets/Settings/Mobile_RPAsset.asset");
            Assert.That(pipeline, Is.Not.Null);
            Assert.That(GraphicsSettings.defaultRenderPipeline, Is.Not.Null);
        }
    }
}
