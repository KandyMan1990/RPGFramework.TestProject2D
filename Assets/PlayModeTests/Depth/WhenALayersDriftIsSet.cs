using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test2D.PlayModeTests.Depth
{
    /// <summary>
    /// Clouds drifting a unit a second to the left, and UseCaseLayerDrift talked to, `SET_LAYER_DRIFT 1 3 0` and `ADD_MONEY 1`.
    /// </summary>
    [PrebuildSetup("Test2D.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenALayersDriftIsSet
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
        public IEnumerator ThenItDriftsTheNewWay()
        {
            yield return m_Depth.Shape.Enter(UseCaseField.DEPTH, 11);

            Transform clouds = UseCaseDepth.Layer("Clouds");
            uint      before = UseCaseMovement.Money;
            float     from   = UseCaseDepth.PlaceOf(clouds);

            yield return Wait.Seconds(0.25f);

            Assert.That(UseCaseDepth.Moved(from, UseCaseDepth.PlaceOf(clouds)), Is.EqualTo(-0.25f).Within(0.05f), "a unit a second to the left");

            yield return m_Depth.Input.Talk();
            yield return Wait.Until(() => UseCaseMovement.Money == before + 1, 2f, "talked to");

            from = UseCaseDepth.PlaceOf(clouds);

            yield return Wait.Seconds(0.25f);

            Assert.That(UseCaseDepth.Moved(from, UseCaseDepth.PlaceOf(clouds)), Is.EqualTo(0.75f).Within(0.08f), "three units a second to the right");
        }

        [UnityTest]
        public IEnumerator ThenItStillFillsTheScreen()
        {
            yield return m_Depth.Shape.Enter(UseCaseField.DEPTH, 11);
            yield return Wait.Seconds(1.3f);

            m_Depth.AssertStripes(UseCaseDepth.PlaceOf(UseCaseDepth.Layer("Clouds")), 13f, 0.1f);
        }
    }
}
