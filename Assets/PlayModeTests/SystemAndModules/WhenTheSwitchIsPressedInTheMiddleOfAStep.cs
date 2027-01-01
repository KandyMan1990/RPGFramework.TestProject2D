using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test2D.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCasePlaceParty on tiles, then X between two of them, the way still held: the step is finished and the leader left on a tile.
    /// </summary>
    [PrebuildSetup("Test2D.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenTheSwitchIsPressedInTheMiddleOfAStep
    {
        private UseCaseInput m_Input;

        [SetUp]
        public void SetUp()
        {
            m_Input = new UseCaseInput();
        }

        [TearDown]
        public void TearDown()
        {
            m_Input.TearDown();
        }

        [UnityTest]
        public IEnumerator ThenTheLeaderIsLeftOnATile()
        {
            yield return UseCaseGame.Enter(UseCaseParties.TILES, 7);
            yield return m_Input.Talk();
            yield return Wait.Until(() => UseCaseParties.IsSwitchEnabled, 5f, "the player may switch");

            Vector3 stood = UseCaseParties.SpawnPoint(7);

            m_Input.Hold(m_Input.Keyboard.sKey);

            yield return Wait.Until(() => UseCaseMovement.Apart(UseCaseParties.First, stood) > 0.3f, 5f, "the leader is between two tiles");
            yield return m_Input.Tap(m_Input.Keyboard.xKey);

            Assert.That(UseCaseParties.Active, Is.EqualTo(0), "the party being played in the middle of the step");

            yield return UseCaseParties.WaitForParty(1);

            m_Input.Release(m_Input.Keyboard.sKey);

            Assert.That(UseCaseMovement.Apart(UseCaseParties.First, stood + Vector3.down), Is.LessThan(0.01f), "how far the leader is from the next tile");
        }
    }
}
