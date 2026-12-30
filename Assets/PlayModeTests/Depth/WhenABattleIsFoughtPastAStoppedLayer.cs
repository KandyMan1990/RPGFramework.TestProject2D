using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test2D.PlayModeTests.Depth
{
    /// <summary>
    /// UseCaseLayerKept: talked to, `SET_LAYER_DRIFT 1 0 0`, a second later `START_BATTLE`, which the placeholder battle wins.
    /// </summary>
    [PrebuildSetup("Test2D.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenABattleIsFoughtPastAStoppedLayer
    {
        private UseCaseDepth m_Depth;

        [SetUp]
        public void SetUp()
        {
            m_Depth = new UseCaseDepth();
        }

        [TearDown]
        public void TearDown()
        {
            m_Depth.TearDown();
        }

        [UnityTest]
        public IEnumerator ThenItIsStillWhereItStopped()
        {
            yield return m_Depth.Shape.Enter(UseCaseField.DEPTH, 12);
            yield return Wait.Seconds(0.3f);
            yield return m_Depth.Input.Talk();
            yield return Wait.Seconds(0.5f);

            float stopped = UseCaseDepth.PlaceOf(UseCaseDepth.Layer("Clouds"));

            yield return Wait.Until(() => UseCaseGame.Scene == UseCaseGame.BATTLE_SCENE, 10f, "the battle started");
            yield return Wait.Until(() => UseCaseGame.Scene == UseCaseGame.FIELD_SCENE && UseCaseGame.Action(UseCaseProject.CONFIRM).enabled, 15f, "the field came back");
            yield return Wait.Seconds(0.5f);

            Assert.That(UseCaseDepth.Moved(stopped, UseCaseDepth.PlaceOf(UseCaseDepth.Layer("Clouds"))), Is.EqualTo(0f).Within(0.01f), "the layer where it had stopped");
        }
    }
}
