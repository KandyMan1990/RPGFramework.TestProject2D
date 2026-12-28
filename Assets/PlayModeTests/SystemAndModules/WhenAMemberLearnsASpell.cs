using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test2D.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseBattleSpoils: the Mage ten experience short of level 2, which teaches them Ember.
    /// </summary>
    [PrebuildSetup("Test2D.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAMemberLearnsASpell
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

        private const string EMBER = "Ember";

        [UnityTest]
        public IEnumerator ThenABoxSaysSo()
        {
            yield return CountToTheBox();

            string said  = UseCaseMenu.ShownNotice;
            string learnt = UseCaseGame.NameOf(UseCaseProject.SECOND_CHARACTER) + " learnt Ember.";

            yield return UseCaseSpoils.Leave();

            Assert.That(said, Is.EqualTo(learnt), "the box names the Mage and the spell");
        }

        [UnityTest]
        public IEnumerator ThenAPressClosesIt()
        {
            yield return CountToTheBox();
            yield return UseCaseMenu.SubmitUntil(() => UseCaseMenu.ShownNotice == null, "a press closed the box");

            bool stillOpen = UseCaseGame.IsMenuOpen && UseCaseSpoils.IsPageShown;

            yield return UseCaseSpoils.Leave();

            Assert.That(stillOpen, Is.True, "the page has the cursor back");
        }

        [UnityTest]
        public IEnumerator ThenTheSpellIsTheirs()
        {
            yield return UseCaseSpoils.Win(m_Input, UseCaseSpoils.SPOILS);

            bool before = UseCaseSpells.Knows(UseCaseSpoils.SECOND, EMBER);

            yield return UseCaseSpoils.Leave();

            Assert.That(before, Is.False, "the Mage not knowing Ember before the count");
            Assert.That(UseCaseSpells.Knows(UseCaseSpoils.SECOND, EMBER), Is.True, "and knowing it after");
        }

        private IEnumerator CountToTheBox()
        {
            yield return UseCaseSpoils.Win(m_Input, UseCaseSpoils.SPOILS);
            yield return UseCaseSpoils.StartCount();
            yield return Wait.Until(() => UseCaseMenu.ShownNotice != null, 4f, "the count ended and a box opened");
        }
    }
}
