using System.Collections;
using NUnit.Framework;
using RPGFramework.Core.Memory;
using UnityEngine.TestTools;

namespace Test2D.PlayModeTests.Windows
{
    /// <summary>
    /// UseCaseNameEntry: talked to, `OPEN_MENU NameEntry` the first character, then `ADD_MONEY 1`.
    /// </summary>
    [PrebuildSetup("Test2D.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAScriptOpensNameEntry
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
        public IEnumerator ThenTheNameIsShownOnThePartyMenu()
        {
            yield return UseCaseNameEntry.OpenOnLeader(m_Input);
            yield return UseCaseNameEntry.ChangeLastLetter(m_Input);

            string name = UseCaseNameEntry.Name;

            yield return UseCaseNameEntry.Leave(m_Input);
            yield return UseCaseMenu.OpenPartyMenu(m_Input);

            string shown = UseCaseNameEntry.ShownOnPartyMenu(UseCaseParty.SlotOf(UseCaseParty.First));

            yield return UseCaseGame.CloseMenu(m_Input);

            Assert.That(shown, Is.EqualTo(name), "the party menu shows the name chosen");
        }

        [UnityTest]
        public IEnumerator ThenTheScriptCarriesOnOnceItCloses()
        {
            yield return UseCaseNameEntry.OpenOnLeader(m_Input);

            uint money = UseCaseGame.ReadUint(CoreVariables.MONEY);

            yield return UseCaseNameEntry.Leave(m_Input);
            yield return Wait.Until(() => UseCaseGame.ReadUint(CoreVariables.MONEY) == money + 1, 5f, "the script's next instruction run");
        }

        [UnityTest]
        public IEnumerator ThenABlankNameKeepsItOpen()
        {
            yield return UseCaseNameEntry.OpenOnLeader(m_Input);
            yield return UseCaseNameEntry.Clear(m_Input);
            yield return UseCaseNameEntry.Confirm(m_Input);
            yield return Wait.Seconds(1f);

            bool open = UseCaseNameEntry.IsOpen;

            // Their own name back, so the game is left at rest.
            yield return UseCaseNameEntry.PutDefaultBack();
            yield return UseCaseNameEntry.Leave(m_Input);

            Assert.That(open, Is.True, "name entry kept open by Confirm with no name");
        }
    }
}
