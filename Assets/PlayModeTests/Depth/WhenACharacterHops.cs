using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test2D.PlayModeTests.Depth
{
    /// <summary>
    /// UseCaseHopping: a unit below the player, hopping in place more than a unit high, so its feet are drawn above the player's.
    /// </summary>
    [PrebuildSetup("Test2D.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenACharacterHops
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
        public IEnumerator ThenItIsStillInFrontOfWhoIsBehind([Values(UseCaseField.DEPTH, UseCaseField.DEPTH_TILES)] string field)
        {
            yield return m_Depth.Shape.Enter(field, 3);

            Transform hopping = UseCaseMovement.Body("UseCaseHopping").Find("Block");

            yield return Wait.Until(() => hopping.position.y > -11.4f, 3f, "the top of its hop");
            yield return null;

            m_Depth.AssertDrawn(UseCaseDepth.Somebody, new Vector3(-2.5f, -11f, 0f), "the hopping character over the player");
        }
    }
}
