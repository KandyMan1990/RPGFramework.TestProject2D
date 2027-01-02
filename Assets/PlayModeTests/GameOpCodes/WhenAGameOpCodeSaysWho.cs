using System.Collections;
using NUnit.Framework;
using RPGFramework.Core.Memory;
using UnityEngine.TestTools;

namespace Test2D.PlayModeTests.GameOpCodes
{
    /// <summary>
    /// UseCaseRestoreMp, by itself as the field loads: the first two members brought to 5 MP, then the game's own
    /// `RESTORE_MP Slot0`, who it means read as the framework's opcodes read it.
    /// </summary>
    [PrebuildSetup("Test2D.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAGameOpCodeSaysWho
    {
        private const string MP     = "Mp";
        private const string MAX_MP = "MaxMp";
        private const string CATCH  = "GateKey";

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
        public IEnumerator ThenOnlyTheyAreChanged()
        {
            yield return UseCaseGame.Enter(UseCaseField.GAME_OPCODES, 0);
            yield return Wait.Until(() => Mp(UseCaseSpells.SECOND) == 5, 5f, "the script brought both to 5 MP");

            // UseCaseFishing runs in this field too, and a catch still to come would go into the next test's new game.
            yield return Wait.Until(() => UseCaseItems.Count(CATCH) == 1, 5f, "the field's other script caught its fish");

            uint maximum = UseCaseGame.ReadUint(CoreVariables.ROSTER, UseCaseItems.LEADER, MAX_MP);

            Assert.That(Mp(UseCaseItems.LEADER), Is.EqualTo(maximum), "the leader's MP restored");
        }

        private static uint Mp(int record) => UseCaseGame.ReadUint(CoreVariables.ROSTER, record, MP);
    }
}
