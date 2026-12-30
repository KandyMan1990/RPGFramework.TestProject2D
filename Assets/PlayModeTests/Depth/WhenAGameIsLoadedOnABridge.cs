using System.Collections;
using NUnit.Framework;
using RPGFramework.Core.SaveData;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test2D.PlayModeTests.Depth
{
    /// <summary>
    /// The party halfway over the bridge, the game saved from the menu there, then that save loaded.
    /// </summary>
    [PrebuildSetup("Test2D.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAGameIsLoadedOnABridge
    {
        private UseCaseDepth m_Depth;
        private string       m_File;

        [SetUp]
        public void SetUp()
        {
            m_Depth = new UseCaseDepth();
            m_File  = null;
        }

        [TearDown]
        public void TearDown()
        {
            m_Depth.TearDown();

            if (m_File != null)
            {
                UseCaseGame.Resolve<ISaveDataService>().TryDeleteSave(m_File);
            }
        }

        [UnityTest]
        public IEnumerator ThenTheyAreAllStillOnIt([Values(UseCaseField.DEPTH, UseCaseField.DEPTH_TILES)] string field)
        {
            yield return m_Depth.Shape.Enter(field, 5);

            Transform player = UseCaseMovement.Body(UseCaseDepth.PLAYER);

            yield return m_Depth.Walk(m_Depth.Input.Keyboard.dKey, () => player.position.x > -3.6f, "the player halfway over");

            Vector3 stood = player.position;

            yield return m_Depth.Input.Tap(m_Depth.Input.Keyboard.qKey);
            yield return Wait.Until(() => UseCaseGame.IsMenuOpen, 5f, "the menu opened over the field");

            ISaveDataService saves = UseCaseGame.Resolve<ISaveDataService>();

            saves.TryGetUnusedSaveFileName(out m_File);
            saves.TryCommitSave(m_File);

            yield return UseCaseGame.CloseMenu(m_Depth.Input);
            yield return UseCaseGame.Load(m_File);
            yield return m_Depth.Shape.Resize(1920, 1080);

            player = UseCaseMovement.Body(UseCaseDepth.PLAYER);

            Assert.That(Vector3.Distance(player.position, stood), Is.LessThan(0.05f), "the player where it stood");
            UseCaseDepth.AssertDepth(UseCaseMovement.Body(UseCaseDepth.FIRST),  UseCaseDepth.BRIDGE, "the first member on the bridge");
            UseCaseDepth.AssertDepth(UseCaseMovement.Body(UseCaseDepth.SECOND), UseCaseDepth.BRIDGE, "the second member on the bridge");
            m_Depth.AssertDrawn(UseCaseDepth.Player, UseCaseDepth.MiddleOf(player), "the player over the deck");
        }
    }
}
