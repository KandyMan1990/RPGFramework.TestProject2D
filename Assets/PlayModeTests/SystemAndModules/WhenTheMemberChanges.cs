using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test2D.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseItemUse: talked to, the second member joined put in the party; the Magic menu, opened on the leader, moved on
    /// to the next member, the party's second.
    /// </summary>
    [PrebuildSetup("Test2D.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenTheMemberChanges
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
        public IEnumerator ThenTheirSpellsAreListed()
        {
            yield return UseCaseItems.Enter(m_Input);

            UseCaseSpells.AddSecondToParty();

            yield return UseCaseMenu.OpenMagicMenu(m_Input, UseCaseItems.LEADER);

            string second = UseCaseSpells.NumbersOf(UseCaseSpells.SECOND);

            yield return UseCaseMenu.TapUntil(m_Input, m_Input.Keyboard.digit3Key, () => UseCaseMenu.ListedSpellNumbers == second, "the second member's spells listed");

            Assert.That(UseCaseMenu.ListedSpellNumbers, Is.EqualTo(second), "the second member's places listed, each with its number");
        }
    }
}
