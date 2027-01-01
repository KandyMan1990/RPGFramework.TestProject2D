using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test2D.PlayModeTests.SystemAndModules
{
    /// <summary>UseCaseParty's party of three: Order chosen on the party menu, then the first two of them.</summary>
    [PrebuildSetup("Test2D.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenTwoMembersChangePlaces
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
        public IEnumerator ThenThePartyIsInItsNewOrder()
        {
            yield return Change();

            Assert.That(UseCaseParty.SlotOf(UseCaseParty.First), Is.EqualTo(1), "the first's place");
            Assert.That(UseCaseParty.SlotOf(UseCaseParty.Second), Is.EqualTo(0), "the second's place");
        }

        [UnityTest]
        public IEnumerator ThenTheCursorIsStillOnThePlaceChosen()
        {
            yield return Change();

            Assert.That(UseCaseOrder.FocusedPlace, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator ThenAnotherTwoMayChange()
        {
            yield return Change();
            yield return UseCaseOrder.Pick(0);
            yield return UseCaseOrder.ChangeWith(0, 2);

            Assert.That(UseCaseParty.SlotOf(UseCaseParty.First), Is.EqualTo(1), "the first's place");
            Assert.That(UseCaseParty.SlotOf(UseCaseParty.Second), Is.EqualTo(2), "the second's place");
        }

        private IEnumerator Change()
        {
            yield return UseCaseGame.Enter(UseCaseField.PARTY, 0);
            yield return UseCaseOrder.Open(m_Input);
            yield return UseCaseOrder.Pick(0);
            yield return UseCaseOrder.ChangeWith(0, 1);
        }
    }
}
