using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test2D.PlayModeTests.Depth
{
    /// <summary>
    /// UseCaseOnBridge: on the deck beside the player, talked to there, `START_BATTLE`, which the placeholder battle wins.
    /// </summary>
    [PrebuildSetup("Test2D.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenABattleIsFoughtOnABridge
    {
        private UseCaseDepth m_Depth;

        [SetUp]
        public void SetUp()
        {
            m_Depth = new UseCaseDepth();
        }

        [TearDown]
        public void TearDown()
        {
            m_Depth.TearDown();
        }

        [UnityTest]
        public IEnumerator ThenThePlayerIsStillOnIt([Values(UseCaseField.DEPTH, UseCaseField.DEPTH_TILES)] string field)
        {
            yield return m_Depth.Shape.Enter(field, 7);
            yield return m_Depth.Input.Talk();
            yield return Wait.Until(() => UseCaseGame.Scene == UseCaseGame.BATTLE_SCENE, 10f, "the battle started");
            yield return Wait.Until(() => UseCaseGame.Scene == UseCaseGame.FIELD_SCENE && UseCaseGame.Action(UseCaseProject.CONFIRM).enabled, 15f, "the field came back");
            yield return m_Depth.Shape.Resize(1920, 1080);

            Transform player = UseCaseMovement.Body(UseCaseDepth.PLAYER);

            UseCaseDepth.AssertDepth(player, UseCaseDepth.BRIDGE, "the player on the bridge");
            m_Depth.AssertDrawn(UseCaseDepth.Player, UseCaseDepth.MiddleOf(player), "the player over the deck");
        }
    }
}
