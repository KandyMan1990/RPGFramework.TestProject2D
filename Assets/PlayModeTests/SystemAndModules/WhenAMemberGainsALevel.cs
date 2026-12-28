using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test2D.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseBattleSpoils: the leader ten experience short of level 2, the fight worth 60.
    /// </summary>
    [PrebuildSetup("Test2D.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAMemberGainsALevel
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
        public IEnumerator ThenTheirLevelRisesAsItCounts()
        {
            yield return UseCaseSpoils.Win(m_Input, UseCaseSpoils.SPOILS);

            int before = UseCaseSpoils.Level(UseCaseItems.LEADER);

            yield return UseCaseSpoils.StartCount();
            yield return Wait.Until(() => UseCaseSpoils.Level(UseCaseItems.LEADER) == before + 1, 3f, "the leader's level rose");

            uint reachedAt = UseCaseSpoils.Experience(UseCaseItems.LEADER);

            yield return UseCaseSpoils.Leave();

            Assert.That(reachedAt, Is.LessThan(UseCaseSpoils.AFTER), "their level rose before the count was over");
        }

        [UnityTest]
        public IEnumerator ThenThePageSaysSo()
        {
            yield return UseCaseSpoils.Win(m_Input, UseCaseSpoils.SPOILS);

            bool before = UseCaseSpoils.Says(UseCaseItems.LEADER, UseCaseSpoils.LEVEL_UP);

            yield return FinishCount();

            bool after = UseCaseSpoils.Says(UseCaseItems.LEADER, UseCaseSpoils.LEVEL_UP);

            yield return UseCaseSpoils.Leave();

            Assert.That(before, Is.False, "nothing said of a level before the count");
            Assert.That(after, Is.True, "the leader's page says Level up!");
        }

        [UnityTest]
        public IEnumerator ThenTheirAttackCountsTheNewLevel()
        {
            yield return UseCaseSpoils.Win(m_Input, UseCaseSpoils.SPOILS);

            int before = UseCaseEquipment.Attack();

            yield return UseCaseSpoils.Leave();

            Assert.That(UseCaseEquipment.Attack(), Is.EqualTo(before + 1), "the leader's Attack a level higher");
        }

        [UnityTest]
        public IEnumerator ThenThePageSaysByHowMuch()
        {
            yield return UseCaseSpoils.Win(m_Input, UseCaseSpoils.SPOILS);

            string before = UseCaseSpoils.Raised(UseCaseItems.LEADER, UseCaseEquipment.ATTACK_FIELD);

            yield return FinishCount();

            string after = UseCaseSpoils.Raised(UseCaseItems.LEADER, UseCaseEquipment.ATTACK_FIELD);

            yield return UseCaseSpoils.Leave();

            Assert.That(before, Is.Empty, "nothing beside the leader's Attack before the count");
            Assert.That(after, Is.EqualTo("+1"), "and what the level added after it");
        }

        private static IEnumerator FinishCount()
        {
            yield return UseCaseSpoils.StartCount();
            yield return Wait.Until(() => UseCaseSpoils.Experience(UseCaseItems.LEADER) == UseCaseSpoils.AFTER, 3f, "the leader's experience was all given");
            yield return null;
        }
    }
}
