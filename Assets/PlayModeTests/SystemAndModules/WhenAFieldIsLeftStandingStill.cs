using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test2D.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseJumpStandingStill, on tiles: talked to, `JUMP_TO_MAP` while the player stands still, between no two tiles.
    /// </summary>
    [PrebuildSetup("Test2D.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAFieldIsLeftStandingStill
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
        public IEnumerator ThenTheNextFieldIsEntered()
        {
            yield return UseCaseGame.Enter(UseCaseParties.TILES, 4);

            yield return m_Input.Talk();

            yield return Wait.Until(() => UseCaseField.IsLoaded(UseCaseParties.FIELD) && !UseCaseField.IsLoaded(UseCaseParties.TILES), 10f, "the next field loaded");
            yield return Wait.Until(() => !UseCaseField.IsCovered() && UseCaseGame.Action(UseCaseProject.CONFIRM).enabled, 10f, "and took the player's input");
        }
    }
}
