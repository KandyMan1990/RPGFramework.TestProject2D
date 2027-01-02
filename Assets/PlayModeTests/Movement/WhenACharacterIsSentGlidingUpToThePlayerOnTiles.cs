using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test2D.PlayModeTests.Movement
{
    /// <summary>
    /// UseCaseGlideToPlayer on tiles: talked to, `SET_ENTITY_POSITION` four to its right, `GLIDE_ENTITY_TO_ENTITY 0 1.5`, `ADD_MONEY 1`,
    /// `WAIT_FOR_MOVEMENT` and `ADD_MONEY 1`.
    /// </summary>
    [PrebuildSetup("Test2D.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenACharacterIsSentGlidingUpToThePlayerOnTiles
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
        public IEnumerator ThenTheScriptGoesOnAndThenWaitsForIt()
        {
            yield return UseCaseGame.Enter(UseCaseField.MOVEMENT_TILES, 37);

            Transform actor  = UseCaseMovement.Body("UseCaseGlideToPlayer");
            Transform player = UseCaseMovement.Body("Player0");
            uint      before = UseCaseMovement.Money;

            yield return m_Input.Talk();
            yield return Wait.Until(() => UseCaseMovement.Money >= before + 1, 2f, "the script went on as it set off");

            Assert.That(UseCaseMovement.Apart(actor, player), Is.GreaterThan(2f), "the script waited for it to arrive before going on");

            yield return Wait.Until(() => UseCaseMovement.Money == before + 2, 6f, "the script went on once it arrived");

            Assert.That(UseCaseMovement.Apart(actor, player), Is.InRange(0.9f, 1.7f), "it stopped short of the player");
        }

        [UnityTest]
        public IEnumerator ThenItGoesAfterAPlayerWhoWalksOff()
        {
            yield return UseCaseGame.Enter(UseCaseField.MOVEMENT_TILES, 37);

            Transform actor  = UseCaseMovement.Body("UseCaseGlideToPlayer");
            Transform player = UseCaseMovement.Body("Player0");
            Vector3   stood  = player.position;
            uint      before = UseCaseMovement.Money;

            yield return m_Input.Talk();
            yield return Wait.Until(() => UseCaseMovement.Money >= before + 1, 2f, "the script went on as it set off");

            m_Input.Hold(m_Input.Keyboard.aKey);

            yield return Wait.Until(() => UseCaseMovement.Apart(player, stood) > 2f, 4f, "the player walked off");

            m_Input.Release(m_Input.Keyboard.aKey);

            yield return Wait.Until(() => UseCaseMovement.Money == before + 2, 6f, "the script went on once it arrived");

            Assert.That(UseCaseMovement.Apart(actor, player), Is.InRange(0.9f, 1.7f), "it stopped short of where the player went");
        }
    }
}
