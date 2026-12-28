using System.Collections;
using NUnit.Framework;
using RPGFramework.Field;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test2D.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseStatuses: talked to, the leader at 50 HP and poisoned, which costs 1 HP every half second walked at 3 units a
    /// second; they walk to the right, or run, in a field with random battles off.
    /// </summary>
    [PrebuildSetup("Test2D.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenThePoisonedLeaderWalks
    {
        private const string PLAYER = "Player0";

        // The ground the leader covers between one loss and the next.
        private const float GROUND_PER_LOSS = 1.5f;

        private UseCaseInput m_Input;
        private float        m_Ground;
        private float        m_Lost;

        [SetUp]
        public void SetUp()
        {
            m_Input  = new UseCaseInput();
            m_Ground = 0f;
            m_Lost   = 0f;
        }

        [TearDown]
        public void TearDown()
        {
            m_Input.TearDown();
        }

        [UnityTest]
        public IEnumerator ThenTheyLoseHp()
        {
            yield return UseCaseStatuses.Enter(m_Input);
            yield return WalkRight(1.5f);

            Assert.That(m_Ground, Is.GreaterThan(GROUND_PER_LOSS), "the leader walked far enough to lose some");
            Assert.That(m_Lost, Is.EqualTo(m_Ground / GROUND_PER_LOSS).Within(1f), "1 HP for every one and a half units");
        }

        [UnityTest]
        public IEnumerator ThenRunningTheSameGroundCostsAsMuch()
        {
            yield return UseCaseStatuses.Enter(m_Input);

            m_Input.Hold(m_Input.Keyboard.leftShiftKey);

            yield return WalkRight(1f);

            m_Input.Release(m_Input.Keyboard.leftShiftKey);

            Assert.That(m_Ground, Is.GreaterThan(2f * GROUND_PER_LOSS + 3f), "the leader ran, further than a walk goes");
            Assert.That(m_Lost, Is.EqualTo(m_Ground / GROUND_PER_LOSS).Within(1f), "1 HP for every one and a half units, however fast");
        }

        private IEnumerator WalkRight(float seconds)
        {
            FieldEntities field = UseCaseField.Loaded();
            Vector3       from  = UseCaseField.PositionOf(field, PLAYER);

            m_Input.Hold(m_Input.Keyboard.dKey);

            yield return Wait.Seconds(seconds);

            m_Input.Release(m_Input.Keyboard.dKey);

            yield return Wait.Seconds(0.2f);

            m_Ground = UseCaseField.GroundDistance(from, UseCaseField.PositionOf(field, PLAYER), UseCaseProject.Up);
            m_Lost   = (float)UseCaseStatuses.HURT - UseCaseItems.Hp(UseCaseItems.LEADER);
        }
    }
}
