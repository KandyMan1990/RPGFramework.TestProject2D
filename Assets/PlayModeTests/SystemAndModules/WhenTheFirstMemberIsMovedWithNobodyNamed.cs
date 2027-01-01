using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test2D.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseParty's party of three, nobody named as the leader, its first moved behind the second on the party menu.
    /// </summary>
    [PrebuildSetup("Test2D.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenTheFirstMemberIsMovedWithNobodyNamed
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
        public IEnumerator ThenTheNewFirstIsPlayed()
        {
            yield return UseCaseGame.Enter(UseCaseField.PARTY, 0);
            yield return UseCaseOrder.Open(m_Input);
            yield return UseCaseOrder.Pick(0);
            yield return UseCaseOrder.ChangeWith(0, 1);
            yield return UseCaseGame.CloseMenu(m_Input);
            yield return Wait.Until(UseCaseGame.TakesInput, 5f, "the field took the player's input");
            yield return Wait.Seconds(0.5f);
            yield return UseCaseOrder.WalkAhead(m_Input, "UseCaseFollower1", "Player0");
        }
    }
}
