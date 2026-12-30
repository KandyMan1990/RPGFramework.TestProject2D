using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test2D.PlayModeTests.Depth
{
    /// <summary>
    /// A bridge from the west bank to the east, and in its way two areas on the ground beneath: UseCaseAreaUnderBridge,
    /// `ADD_MONEY 1`, and UseCaseAreaEveryLevel, for every level, `ADD_MONEY 10`.
    /// </summary>
    [PrebuildSetup("Test2D.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenThePartyWalksOverABridge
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
        public IEnumerator ThenEachMemberIsOnIt([Values(UseCaseField.DEPTH, UseCaseField.DEPTH_TILES)] string field)
        {
            yield return m_Depth.Shape.Enter(field, 5);

            Transform player = UseCaseMovement.Body(UseCaseDepth.PLAYER);
            Transform first  = UseCaseMovement.Body(UseCaseDepth.FIRST);
            Transform second = UseCaseMovement.Body(UseCaseDepth.SECOND);

            yield return m_Depth.Walk(m_Depth.Input.Keyboard.dKey, () => player.position.x > -3.6f, "the player halfway over");

            UseCaseDepth.AssertDepth(player, UseCaseDepth.BRIDGE, "the player on the bridge");
            UseCaseDepth.AssertDepth(first,  UseCaseDepth.BRIDGE, "the first member on the bridge");
            UseCaseDepth.AssertDepth(second, UseCaseDepth.BRIDGE, "the second member on the bridge");
            m_Depth.AssertDrawn(UseCaseDepth.Player, UseCaseDepth.MiddleOf(player), "the player over the deck");
            m_Depth.AssertDrawn(UseCaseDepth.Member, UseCaseDepth.MiddleOf(second), "the second member over the deck");
        }

        [UnityTest]
        public IEnumerator ThenItIsOnTheGroundOnTheFarBank([Values(UseCaseField.DEPTH, UseCaseField.DEPTH_TILES)] string field)
        {
            yield return m_Depth.Shape.Enter(field, 5);

            Transform player = UseCaseMovement.Body(UseCaseDepth.PLAYER);

            yield return m_Depth.Walk(m_Depth.Input.Keyboard.dKey, () => player.position.x > 3.4f, "the player over the bridge");

            UseCaseDepth.AssertDepth(player, UseCaseDepth.GROUND, "the player on the ground");
            UseCaseDepth.AssertDepth(UseCaseMovement.Body(UseCaseDepth.SECOND), UseCaseDepth.GROUND, "the second member on the ground");
        }

        [UnityTest]
        public IEnumerator ThenOnlyTheAreaForEveryLevelIsEntered([Values(UseCaseField.DEPTH, UseCaseField.DEPTH_TILES)] string field)
        {
            yield return m_Depth.Shape.Enter(field, 5);

            Transform player = UseCaseMovement.Body(UseCaseDepth.PLAYER);
            uint      before = UseCaseMovement.Money;

            yield return m_Depth.Walk(m_Depth.Input.Keyboard.dKey, () => player.position.x > 0.4f, "the player over the bridge");

            Assert.That(UseCaseMovement.Money, Is.EqualTo(before + 10), "the money of the area for every level alone");
        }
    }
}
