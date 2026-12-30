using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test2D.PlayModeTests.Depth
{
    /// <summary>
    /// UseCaseUnderBridge: on the ground beneath the deck, `ADD_MONEY 1` as it is talked to.
    /// </summary>
    [PrebuildSetup("Test2D.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenSomebodyIsUnderABridge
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
        public IEnumerator ThenTheyAreNotTalkedToFromAbove([Values(UseCaseField.DEPTH, UseCaseField.DEPTH_TILES)] string field)
        {
            yield return m_Depth.Shape.Enter(field, 8);

            uint before = UseCaseMovement.Money;

            yield return m_Depth.Input.Talk();
            yield return Wait.Seconds(0.5f);

            Assert.That(UseCaseMovement.Money, Is.EqualTo(before), "nothing said from the deck");
        }

        [UnityTest]
        public IEnumerator ThenTheyAreTalkedToFromBelow([Values(UseCaseField.DEPTH, UseCaseField.DEPTH_TILES)] string field)
        {
            yield return m_Depth.Shape.Enter(field, 9);

            uint before = UseCaseMovement.Money;

            yield return m_Depth.Input.Talk();
            yield return Wait.Until(() => UseCaseMovement.Money == before + 1, 2f, "talked to from the ground");
        }

        [UnityTest]
        public IEnumerator ThenTheyAreWalkedOver([Values(UseCaseField.DEPTH, UseCaseField.DEPTH_TILES)] string field)
        {
            yield return m_Depth.Shape.Enter(field, 8);

            Transform player = UseCaseMovement.Body(UseCaseDepth.PLAYER);

            yield return m_Depth.Walk(m_Depth.Input.Keyboard.wKey, () => player.position.y > 1.2f, "the player over whoever is beneath");

            UseCaseDepth.AssertDepth(player, UseCaseDepth.BRIDGE, "the player still on the bridge");
            m_Depth.AssertDrawn(UseCaseDepth.Player, player.position + Vector3.up * 1.4f, "the player's head, which the member behind does not reach, over the railing beyond");
        }
    }
}
