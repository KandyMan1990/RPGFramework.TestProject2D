using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test2D.PlayModeTests.Depth
{
    /// <summary>
    /// The menu opened over the field with the player beneath the deck, then closed.
    /// </summary>
    [PrebuildSetup("Test2D.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenTheMenuIsOpenedUnderABridge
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
        public IEnumerator ThenThePlayerIsStillUnderIt([Values(UseCaseField.DEPTH, UseCaseField.DEPTH_TILES)] string field)
        {
            yield return m_Depth.Shape.Enter(field, 9);

            yield return m_Depth.Input.Tap(m_Depth.Input.Keyboard.qKey);
            yield return Wait.Until(() => UseCaseGame.IsMenuOpen, 5f, "the menu opened over the field");
            yield return UseCaseGame.CloseMenu(m_Depth.Input);
            yield return Wait.Until(() => UseCaseGame.Action(UseCaseProject.CONFIRM).enabled, 5f, "the field took the player's input");

            Transform player = UseCaseMovement.Body(UseCaseDepth.PLAYER);

            UseCaseDepth.AssertDepth(player, UseCaseDepth.GROUND, "the player on the ground");
            m_Depth.AssertDrawn(UseCaseDepth.Deck, new Vector3(player.position.x, 0.5f, 0f), "the deck over the player");
        }
    }
}
