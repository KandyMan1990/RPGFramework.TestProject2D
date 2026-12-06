using System.Collections;
using NUnit.Framework;
using UnityEngine.UIElements;
using UnityEngine.TestTools;

namespace Test2D.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// A new playthrough at UseCaseItemUse, not talked to: in the Equip menu, opened on the leader, the Charm is put on
    /// and Remove All chosen, which asks first; Yes takes off what may come off, the weapon and the armour slots never
    /// empty.
    /// </summary>
    [PrebuildSetup("Test2D.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenEverythingIsRemoved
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
        public IEnumerator ThenItAsksFirst()
        {
            yield return UseCaseEquipment.Enter(m_Input);
            yield return UseCaseEquipment.AskToRemoveAll();

            bool charm = UseCaseEquipment.IsWorn(UseCaseEquipment.ACCESSORY, UseCaseEquipment.CHARM);

            yield return UseCaseGame.CloseMenu(m_Input);

            Assert.That(charm, Is.True, "the Charm still on while the question waits");
        }

        [UnityTest]
        public IEnumerator ThenOnlyTheAccessoryComesOff()
        {
            yield return UseCaseEquipment.Enter(m_Input);
            yield return UseCaseEquipment.AskToRemoveAll();
            yield return UseCaseMenu.MoveUntil(NavigationMoveEvent.Direction.Left, () => UseCaseMenu.FocusedName == UseCaseEquipment.YES, "the cursor reached Yes");

            UseCaseMenu.Submit();

            yield return Wait.Until(() => UseCaseEquipment.Worn(UseCaseEquipment.ACCESSORY) == 0, 5f, "Remove All took the Charm off");
            yield return UseCaseGame.CloseMenu(m_Input);

            Assert.That(UseCaseEquipment.IsWorn(UseCaseEquipment.WEAPON, UseCaseEquipment.BRONZE_SWORD), Is.True, "the BronzeSword left on");
            Assert.That(UseCaseEquipment.IsWorn(UseCaseEquipment.ARMOUR, UseCaseEquipment.LEATHER_VEST), Is.True, "the LeatherVest left on");
        }
    }
}
