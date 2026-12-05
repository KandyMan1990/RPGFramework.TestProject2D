using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test2D.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseItemUse: talked to, the leader's HP brought to 1, and their MP spent; in the Magic menu, opened on the
    /// leader, Mend is chosen.
    /// </summary>
    [PrebuildSetup("Test2D.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenTheCasterLacksMp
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
        public IEnumerator ThenItIsRefused()
        {
            yield return UseCaseItems.Enter(m_Input);

            UseCaseSpells.SpendLeadersMp();

            yield return UseCaseMenu.OpenMagicMenu(m_Input, UseCaseItems.LEADER);

            UseCaseMenu.Submit();

            yield return Wait.Seconds(0.5f);

            Assert.That(UseCaseMenu.FocusedSpellRow, Is.EqualTo(UseCaseSpells.MEND_ROW), "the cursor still on Mend, no member chosen for it");
        }
    }
}
