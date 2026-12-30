using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test2D.PlayModeTests.Depth
{
    /// <summary>
    /// The party from the south, beneath the bridge's deck and out to the north, across the same two areas:
    /// UseCaseAreaUnderBridge, `ADD_MONEY 1`, and UseCaseAreaEveryLevel, `ADD_MONEY 10`.
    /// </summary>
    [PrebuildSetup("Test2D.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenThePartyWalksUnderABridge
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
        public IEnumerator ThenItIsDrawnBeneathTheDeck([Values(UseCaseField.DEPTH, UseCaseField.DEPTH_TILES)] string field)
        {
            yield return m_Depth.Shape.Enter(field, 6);

            Transform player = UseCaseMovement.Body(UseCaseDepth.PLAYER);

            m_Depth.AssertDrawn(UseCaseDepth.Player, UseCaseDepth.MiddleOf(player), "the player before the bridge");

            yield return m_Depth.Walk(m_Depth.Input.Keyboard.wKey, () => player.position.y > 1.4f, "the player beneath the deck");

            UseCaseDepth.AssertDepth(player, UseCaseDepth.GROUND, "the player still on the ground");
            m_Depth.AssertDrawn(UseCaseDepth.Deck, new Vector3(player.position.x, 1.65f, 0f), "the deck over the player");
        }

        [UnityTest]
        public IEnumerator ThenItComesOutTheOtherSide([Values(UseCaseField.DEPTH, UseCaseField.DEPTH_TILES)] string field)
        {
            yield return m_Depth.Shape.Enter(field, 6);

            Transform player = UseCaseMovement.Body(UseCaseDepth.PLAYER);

            yield return m_Depth.Walk(m_Depth.Input.Keyboard.wKey, () => player.position.y > 4.4f, "the player north of the bridge");

            UseCaseDepth.AssertDepth(player, UseCaseDepth.GROUND, "the player on the ground");
            m_Depth.AssertDrawn(UseCaseDepth.Player, UseCaseDepth.MiddleOf(player), "the player in sight again");
        }

        [UnityTest]
        public IEnumerator ThenBothAreasAreEntered([Values(UseCaseField.DEPTH, UseCaseField.DEPTH_TILES)] string field)
        {
            yield return m_Depth.Shape.Enter(field, 6);

            Transform player = UseCaseMovement.Body(UseCaseDepth.PLAYER);
            uint      before = UseCaseMovement.Money;

            yield return m_Depth.Walk(m_Depth.Input.Keyboard.wKey, () => player.position.y > 3.4f, "the player north of the bridge");

            Assert.That(UseCaseMovement.Money, Is.EqualTo(before + 11), "the money of both areas");
        }
    }
}
