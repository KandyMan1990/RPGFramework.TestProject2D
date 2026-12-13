using System.Collections;
using NUnit.Framework;
using RPGFramework.Menu.UI;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace Test2D.PlayModeTests.Windows
{
    /// <summary>
    /// UseCaseMagicShop: Mend chosen, and the leader, who knows it, chosen to learn it.
    /// </summary>
    [PrebuildSetup("Test2D.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenTheMemberKnowsTheSpell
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
        public IEnumerator ThenNothingIsBought()
        {
            yield return UseCaseShops.EnterMagicShop(m_Input);
            yield return UseCaseShops.ChooseForMember();
            yield return UseCaseMenu.MoveUntil(NavigationMoveEvent.Direction.Up, () => UseCaseMenu.FocusedMember == UseCaseItems.LEADER, "the cursor reached the leader");

            uint before = UseCaseShops.Money;

            UseCaseMenu.Submit();

            yield return Wait.Seconds(0.5f);

            Assert.That(UseCaseMenu.FocusedMember, Is.EqualTo(UseCaseItems.LEADER), "the cursor still on the leader");
            Assert.That(UseCaseShops.Money,        Is.EqualTo(before),              "no money taken");

            yield return UseCaseShops.Leave(m_Input);
        }

        [UnityTest]
        public IEnumerator ThenTheShopkeeperSaysWhy()
        {
            yield return UseCaseShops.EnterMagicShop(m_Input);
            yield return UseCaseShops.ChooseForMember();
            yield return UseCaseMenu.MoveUntil(NavigationMoveEvent.Direction.Up, () => UseCaseMenu.FocusedMember == UseCaseItems.LEADER, "the cursor reached the leader");

            UseCaseMenu.Submit();

            yield return Wait.Until(() => UseCaseShops.Says(ShopMoment.NoUse), 5f, "the shop said the leader has no use for it");

            yield return UseCaseShops.Leave(m_Input);
        }
    }
}
