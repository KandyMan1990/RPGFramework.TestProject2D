using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Memory;
using RPGFramework.Core.Store;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.UI;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace Test2D.PlayModeTests.Windows
{
    /// <summary>
    /// Every member's HP and MP at five digits, as the longest a game shows, in the Item and Magic menus' list of whom to use something on.
    /// </summary>
    [PrebuildSetup("Test2D.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenThePartysHpIsLong
    {
        private const uint LONG = 99999;

        // The list of members, by its name in both layouts.
        private const string PARTY = "Party";

        // The Magic menu's caster by its element's name, their MP by its fields', and the least gap before it, in the UI's units.
        private const string CASTER = "Member";
        private const string MP     = "Mp";
        private const string MAX_MP = "MaxMp";
        private const float  CLEAR  = 24f;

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
        public IEnumerator ThenTheItemMenuShowsEachMaximumWhole()
        {
            yield return Enter();
            yield return UseCaseGame.OpenMenu(MenuIds.Item, 0);
            yield return Wait.Until(() => UseCaseMenu.FocusedItemRow >= 0, 5f, "the Item menu opened on its list");
            yield return CheckTheMaximums(UseCaseMenu.ITEM_LAYOUT);
        }

        [UnityTest]
        public IEnumerator ThenTheMagicMenuShowsEachMaximumWhole()
        {
            yield return OpenTheMagicMenu();
            yield return CheckTheMaximums(UseCaseMenu.MAGIC_LAYOUT);
        }

        [UnityTest]
        public IEnumerator ThenTheCastersHpIsClearOfTheirMp()
        {
            yield return OpenTheMagicMenu();

            VisualElement caster  = UseCaseUI.Find(UseCaseMenu.MAGIC_LAYOUT).Q(CASTER);
            Label         maximum = FindNumber(caster, CoreVariables.ROSTER_MAX_HP);
            VisualElement mp      = FindNumber(caster, MP).parent;
            float         gap     = mp.worldBound.xMin - maximum.worldBound.xMax;

            yield return UseCaseGame.CloseMenu(m_Input);

            Assert.That(gap, Is.GreaterThan(CLEAR), "the caster's MP starts well after their maximum HP ends");
        }

        private static IEnumerator Enter()
        {
            yield return UseCaseGame.Enter(UseCaseField.SYSTEM, UseCaseItems.SPAWN);

            int records = UseCaseGame.Resolve<IPartyStore>().RosterSize;

            for (int record = 0; record < records; record++)
            {
                UseCaseGame.WriteUint(CoreVariables.ROSTER, record, CoreVariables.ROSTER_HP,     LONG);
                UseCaseGame.WriteUint(CoreVariables.ROSTER, record, CoreVariables.ROSTER_MAX_HP, LONG);
                UseCaseGame.WriteUint(CoreVariables.ROSTER, record, MP,                          LONG);
                UseCaseGame.WriteUint(CoreVariables.ROSTER, record, MAX_MP,                      LONG);
            }
        }

        private IEnumerator OpenTheMagicMenu()
        {
            yield return Enter();
            yield return UseCaseMenu.OpenMagicMenu(m_Input, 0);
        }

        // Each maximum shown ends inside the list, which cuts off whatever does not.
        private IEnumerator CheckTheMaximums(string layout)
        {
            ScrollView              list    = UseCaseUI.Find(layout).Q<ScrollView>(PARTY);
            List<PartyMemberNumber> numbers = list.Query<PartyMemberNumber>().ToList();
            float                   edge    = list.contentViewport.worldBound.xMax;
            int                     shown   = 0;
            float                   worst   = float.MinValue;

            for (int i = 0; i < numbers.Count; i++)
            {
                PartyMemberNumber number = numbers[i];

                if (number.Field != CoreVariables.ROSTER_MAX_HP || string.IsNullOrEmpty(number.text))
                {
                    continue;
                }

                shown++;
                worst = Mathf.Max(worst, EndOf(number) - edge);
            }

            yield return UseCaseGame.CloseMenu(m_Input);

            Assert.That(shown, Is.GreaterThan(0), "the list showed someone");
            Assert.That(worst, Is.LessThanOrEqualTo(0f), "every maximum ends inside the list");
        }

        // Where a number's text ends, as a label too narrow for it draws past its own box.
        private static float EndOf(Label number)
        {
            float text = number.MeasureTextSize(number.text, float.NaN, VisualElement.MeasureMode.Undefined, float.NaN, VisualElement.MeasureMode.Undefined).x;

            return number.worldBound.xMin + Mathf.Max(text, number.worldBound.width);
        }

        private static Label FindNumber(VisualElement of, string field)
        {
            List<PartyMemberNumber> numbers = of.Query<PartyMemberNumber>().ToList();

            for (int i = 0; i < numbers.Count; i++)
            {
                if (numbers[i].Field == field)
                {
                    return numbers[i];
                }
            }

            return null;
        }
    }
}
