using System.Collections;
using NUnit.Framework;
using UnityEngine.UIElements;
using UnityEngine.TestTools;

namespace Test2D.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// A new playthrough at UseCaseItemUse, not talked to: in the Equip menu, opened on the leader, Optimise is chosen,
    /// the IronSword carried rating higher than the BronzeSword worn.
    /// </summary>
    [PrebuildSetup("Test2D.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenTheMemberIsOptimised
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
        public IEnumerator ThenTheyWearTheIronSword()
        {
            yield return UseCaseEquipment.Enter(m_Input);
            yield return UseCaseMenu.MoveUntil(NavigationMoveEvent.Direction.Up, () => UseCaseMenu.FocusedName == UseCaseEquipment.REMOVE_ALL, "the cursor reached Remove All");
            yield return UseCaseMenu.MoveUntil(NavigationMoveEvent.Direction.Right, () => UseCaseMenu.FocusedName == UseCaseEquipment.OPTIMISE, "the cursor reached Optimise");

            UseCaseMenu.Submit();

            yield return Wait.Until(() => UseCaseEquipment.IsWorn(UseCaseEquipment.WEAPON, UseCaseEquipment.IRON_SWORD), 5f, "Optimise put the IronSword on");
            yield return UseCaseGame.CloseMenu(m_Input);

            Assert.That(UseCaseEquipment.IsWorn(UseCaseEquipment.WEAPON, UseCaseEquipment.IRON_SWORD), Is.True, "the leader wears the IronSword");
        }
    }
}
