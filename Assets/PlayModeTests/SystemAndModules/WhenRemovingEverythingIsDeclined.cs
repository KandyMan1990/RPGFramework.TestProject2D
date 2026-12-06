using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test2D.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// A new playthrough at UseCaseItemUse, not talked to: in the Equip menu, opened on the leader, the Charm is put on,
    /// Remove All chosen and its question answered No.
    /// </summary>
    [PrebuildSetup("Test2D.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenRemovingEverythingIsDeclined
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
        public IEnumerator ThenNothingComesOff()
        {
            yield return UseCaseEquipment.Enter(m_Input);
            yield return UseCaseEquipment.AskToRemoveAll();

            UseCaseMenu.Submit();

            yield return Wait.Until(() => UseCaseMenu.FocusedName == UseCaseEquipment.REMOVE_ALL, 5f, "the question closed, the cursor back on Remove All");
            yield return UseCaseGame.CloseMenu(m_Input);

            Assert.That(UseCaseEquipment.IsWorn(UseCaseEquipment.ACCESSORY, UseCaseEquipment.CHARM), Is.True, "the Charm still on");
        }
    }
}
