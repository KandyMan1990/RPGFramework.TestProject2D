using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test2D.PlayModeTests.Windows
{
    /// <summary>
    /// UseCaseCodex, from spawn point 19 of UseCaseWindows: talked to, `SET_CODEX_STATE` puts Arrival, a journal entry, in
    /// state 1; then the party menu's Codex, its Journal listed.
    /// </summary>
    [PrebuildSetup("Test2D.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAScriptFindsAnEntry
    {
        private const int  SPAWN = 19;
        private const byte SET   = 1;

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
        public IEnumerator ThenItIsListedInItsCategory()
        {
            yield return UseCaseGame.Enter(UseCaseField.WINDOWS, SPAWN);
            yield return m_Input.Talk();
            yield return Wait.Until(() => UseCaseGame.ReadByte(UseCaseProject.CODEX_ARRAY, UseCaseProject.CODEX_ELEMENT) == SET, 5f, "the entry found");
            yield return UseCaseMenu.OpenCodex(m_Input, UseCaseProject.CODEX_CATEGORY);

            Assert.That(UseCaseMenu.ListedEntries, Is.EqualTo(1), "the entry listed, the category's only entry");

            yield return UseCaseGame.CloseMenu(m_Input);
        }
    }
}
