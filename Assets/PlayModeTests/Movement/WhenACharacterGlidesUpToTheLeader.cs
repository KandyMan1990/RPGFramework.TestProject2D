using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test2D.PlayModeTests.Movement
{
    /// <summary>
    /// UseCaseGlideToLeaderAndWait moving freely: talked to, `SET_ENTITY_POSITION` four to its right,
    /// `GLIDE_ENTITY_TO_PARTY_MEMBER_AND_WAIT 0 1.5`, the leader the player plays, and `ADD_MONEY 1`.
    /// </summary>
    [PrebuildSetup("Test2D.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenACharacterGlidesUpToTheLeader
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
        public IEnumerator ThenItStopsShortOfThePlayerWithoutWalking()
        {
            yield return UseCaseGame.Enter(UseCaseField.MOVEMENT, 38);

            Transform actor  = UseCaseMovement.Body("UseCaseGlideToLeaderAndWait");
            Transform player = UseCaseMovement.Body("Player0");
            Vector3   placed = actor.position + Vector3.right * 4f;
            uint      before = UseCaseMovement.Money;
            Animator  sprite = UseCaseAnimation.AnimatorOf(actor);
            float     walked = 0f;

            yield return m_Input.Talk();
            yield return Wait.Until(() =>
                                    {
                                        walked = Mathf.Max(walked, sprite.GetFloat("Speed"));

                                        return UseCaseMovement.Money == before + 1;
                                    }, 6f, "the script went on once it arrived");

            Assert.That(UseCaseMovement.Apart(actor, placed), Is.GreaterThan(1f), "it moved from where it was put");
            Assert.That(UseCaseMovement.Apart(actor, player), Is.InRange(0.9f, 1.7f), "it stopped short of the player");
            Assert.That(walked, Is.Zero, "it never showed its walk");
            Assert.That(sprite.GetFloat("FacingX"), Is.LessThan(-0.5f), "its sprite faces the way it went");
        }
    }
}
