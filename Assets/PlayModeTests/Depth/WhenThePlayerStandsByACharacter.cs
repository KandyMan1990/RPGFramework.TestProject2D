using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test2D.PlayModeTests.Depth
{
    /// <summary>
    /// UseCaseStoodBy: the player a unit below it on the screen, then a unit above.
    /// </summary>
    [PrebuildSetup("Test2D.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenThePlayerStandsByACharacter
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
        public IEnumerator ThenThePlayerBelowIsInFront([Values(UseCaseField.DEPTH, UseCaseField.DEPTH_TILES)] string field)
        {
            yield return m_Depth.Shape.Enter(field, 0);

            m_Depth.AssertDrawn(UseCaseDepth.Player, new Vector3(-15.5f, -11.25f, 0f), "the player's head over the character's feet");
        }

        [UnityTest]
        public IEnumerator ThenThePlayerAboveIsBehind([Values(UseCaseField.DEPTH, UseCaseField.DEPTH_TILES)] string field)
        {
            yield return m_Depth.Shape.Enter(field, 1);

            m_Depth.AssertDrawn(UseCaseDepth.Somebody, new Vector3(-15.5f, -10.25f, 0f), "the character's head over the player's feet");
        }
    }
}
