using System.Collections;
using NUnit.Framework;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Test2D.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseBattleSpoils, the module router's config having the victory screens replace the battle.
    /// </summary>
    [PrebuildSetup("Test2D.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenTheSpoilsTakeTheBattlesPlace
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
        public IEnumerator ThenTheBattleHasGone()
        {
            yield return UseCaseSpoils.Win(m_Input, UseCaseSpoils.SPOILS);

            bool loaded = SceneManager.GetSceneByName(UseCaseGame.BATTLE_SCENE).isLoaded;

            yield return UseCaseSpoils.Leave();

            Assert.That(loaded, Is.False, "nothing of the battle under the victory screens");
        }

        [UnityTest]
        public IEnumerator ThenTheBattleIsCoveredBeforeTheyShow()
        {
            yield return UseCaseSpoils.StartBattle(m_Input, UseCaseSpoils.SPOILS);
            yield return Wait.Until(() => !UseCaseField.IsCovered(), 5f, "the battle was revealed");

            bool covered = false;

            yield return Wait.Until(() =>
                                    {
                                        covered |= UseCaseField.IsCovered();

                                        return UseCaseSpoils.IsPageShown && !UseCaseField.IsCovered();
                                    }, 15f, "the battle was won and the first page revealed");

            yield return UseCaseSpoils.Leave();

            Assert.That(covered, Is.True, "the screen covered between the battle and the page");
        }
    }
}
