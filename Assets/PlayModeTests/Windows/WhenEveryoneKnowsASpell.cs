using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test2D.PlayModeTests.Windows
{
    /// <summary>
    /// UseCaseMagicShop: Mend bought for the third member, the only one who does not know it.
    /// </summary>
    [PrebuildSetup("Test2D.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenEveryoneKnowsASpell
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
        public IEnumerator ThenItsRowIsGreyed()
        {
            yield return UseCaseShops.EnterMagicShop(m_Input);

            Assert.That(UseCaseShops.IsGreyed(UseCaseShops.MEND_ROW), Is.False, "Mend on sale while someone does not know it");

            yield return UseCaseShops.ChooseForMember();
            yield return UseCaseMenu.SubmitUntil(() => UseCaseShops.FocusedRow >= 0, "Mend bought for the third member, the shop asking for no one else");

            Assert.That(UseCaseShops.IsGreyed(UseCaseShops.MEND_ROW), Is.True, "Mend greyed once everyone knows it");

            yield return UseCaseShops.Leave(m_Input);
        }
    }
}
