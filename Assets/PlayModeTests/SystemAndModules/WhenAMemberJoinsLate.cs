using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test2D.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseLateJoiner: `ADD_EXPERIENCE Everyone 300` and `GET_LEVEL Everyone`, then the Mage, who leaves first,
    /// joins, 50 HP down, with `RAISE_LEVEL` to that level and `REST`.
    /// </summary>
    [PrebuildSetup("Test2D.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAMemberJoinsLate
    {
        private const string EMBER = "Ember";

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
        public IEnumerator ThenTheScriptReadTheAverageLevel()
        {
            yield return Meet();

            Assert.That(UseCaseGame.ReadUshort(UseCaseProject.ITEM_COUNT), Is.EqualTo(UseCaseMembers.PARTYS_LEVEL));
        }

        [UnityTest]
        public IEnumerator ThenTheyAreAtThatLevel()
        {
            yield return Meet();

            Assert.That(UseCaseSpoils.Level(UseCaseMembers.LateRecord), Is.EqualTo(UseCaseMembers.PARTYS_LEVEL));
        }

        [UnityTest]
        public IEnumerator ThenTheyAreRested()
        {
            yield return Meet();

            Assert.That(UseCaseItems.Hp(UseCaseMembers.LateRecord), Is.EqualTo(UseCaseItems.FULL));
        }

        [UnityTest]
        public IEnumerator ThenTheyHaveLearntWhatALevelTeaches()
        {
            yield return UseCaseGame.Enter(UseCaseField.PARTY, UseCaseMembers.LATE);

            Assert.That(UseCaseSpells.Knows(UseCaseMembers.LateRecord, EMBER), Is.False, "the Mage does not know Ember at level 1");

            yield return Join();

            Assert.That(UseCaseSpells.Knows(UseCaseMembers.LateRecord, EMBER), Is.True, "level 2, passed on the way, taught it");
        }

        private IEnumerator Meet()
        {
            yield return UseCaseGame.Enter(UseCaseField.PARTY, UseCaseMembers.LATE);
            yield return Join();
        }

        private IEnumerator Join()
        {
            return UseCaseMembers.Talk(m_Input, () => UseCaseMembers.HasLateJoined && UseCaseSpoils.Level(UseCaseMembers.LateRecord) > 1, "they joined and their level rose");
        }
    }
}
