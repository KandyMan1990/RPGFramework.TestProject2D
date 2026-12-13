using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test2D.PlayModeTests.Windows
{
    /// <summary>
    /// UseCaseMagicShop: Soothe, at 550, which the leader alone knows, bought for the second member.
    /// </summary>
    [PrebuildSetup("Test2D.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenASpellIsBoughtForAMember
    {
        private const string SOOTHE       = "Soothe";
        private const uint   SOOTHE_PRICE = 550;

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
        public IEnumerator ThenItsPriceIsTaken()
        {
            yield return UseCaseShops.EnterMagicShop(m_Input);
            yield return UseCaseShops.FocusRow(UseCaseShops.SOOTHE_ROW);
            yield return UseCaseShops.ChooseForMember();

            uint before = UseCaseShops.Money;

            yield return UseCaseMenu.SubmitUntil(() => UseCaseShops.FocusedRow >= 0, "Soothe bought for the second member, the first with a use for it");

            Assert.That(UseCaseShops.Money, Is.EqualTo(before - SOOTHE_PRICE), "Soothe's price taken");

            yield return UseCaseShops.Leave(m_Input);
        }

        [UnityTest]
        public IEnumerator ThenTheyKnowIt()
        {
            yield return UseCaseShops.EnterMagicShop(m_Input);
            yield return UseCaseShops.FocusRow(UseCaseShops.SOOTHE_ROW);
            yield return UseCaseShops.ChooseForMember();

            yield return UseCaseMenu.SubmitUntil(() => UseCaseShops.FocusedRow >= 0, "Soothe bought for the second member, the first with a use for it");

            Assert.That(UseCaseSpells.Knows(UseCaseSpells.SECOND, SOOTHE), Is.True, "the second member knows Soothe");

            yield return UseCaseShops.Leave(m_Input);
        }

        [UnityTest]
        public IEnumerator ThenTheOthersDoNot()
        {
            yield return UseCaseShops.EnterMagicShop(m_Input);
            yield return UseCaseShops.FocusRow(UseCaseShops.SOOTHE_ROW);
            yield return UseCaseShops.ChooseForMember();

            yield return UseCaseMenu.SubmitUntil(() => UseCaseShops.FocusedRow >= 0, "Soothe bought for the second member, the first with a use for it");

            Assert.That(UseCaseSpells.Knows(UseCaseProject.RESERVE_RECORD, SOOTHE), Is.False, "the third member still does not know Soothe");

            yield return UseCaseShops.Leave(m_Input);
        }
    }
}
