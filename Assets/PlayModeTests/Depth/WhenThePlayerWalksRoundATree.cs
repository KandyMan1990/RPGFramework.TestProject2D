using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test2D.PlayModeTests.Depth
{
    /// <summary>
    /// A tree sorted by its foot, the player below it and then walking round to behind it.
    /// </summary>
    [PrebuildSetup("Test2D.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenThePlayerWalksRoundATree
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
        public IEnumerator ThenItHidesThePlayerBehindIt([Values(UseCaseField.DEPTH, UseCaseField.DEPTH_TILES)] string field)
        {
            yield return m_Depth.Shape.Enter(field, 2);

            Transform player = UseCaseMovement.Body(UseCaseDepth.PLAYER);
            bool      tiles  = field == UseCaseField.DEPTH_TILES;

            m_Depth.AssertDrawn(UseCaseDepth.Player, new Vector3(-8.5f, -11.25f, 0f), "the player's head over the tree's foot");

            yield return m_Depth.Walk(m_Depth.Input.Keyboard.dKey, () => player.position.x > (tiles ? -7.6f : -7.2f), "the player to the tree's right");
            yield return m_Depth.Walk(m_Depth.Input.Keyboard.wKey, () => player.position.y > (tiles ? -10.6f : -10.4f), "the player past the tree's foot");
            yield return m_Depth.Walk(m_Depth.Input.Keyboard.aKey, () => player.position.x < -8.4f, "the player behind the tree");

            m_Depth.AssertDrawn(UseCaseDepth.Tree, new Vector3(-8.5f, UseCaseDepth.MiddleOf(player).y, 0f), "the tree over the player");
        }
    }
}
