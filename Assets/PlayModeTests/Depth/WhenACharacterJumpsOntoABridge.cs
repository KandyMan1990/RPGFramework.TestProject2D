using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test2D.PlayModeTests.Depth
{
    /// <summary>
    /// UseCaseJumpsOntoBridge: on the ground south of the bridge, talked to, `JUMP_ENTITY_AND_WAIT` onto its deck and `ADD_MONEY 1`.
    /// </summary>
    [PrebuildSetup("Test2D.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenACharacterJumpsOntoABridge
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
        public IEnumerator ThenItStandsOnTheDeck([Values(UseCaseField.DEPTH, UseCaseField.DEPTH_TILES)] string field)
        {
            yield return m_Depth.Shape.Enter(field, 10);

            uint before = UseCaseMovement.Money;

            yield return m_Depth.Input.Talk();
            yield return Wait.Until(() => UseCaseMovement.Money == before + 1, 4f, "it landed");
            yield return null;

            Transform jumped = UseCaseMovement.Body("UseCaseJumpsOntoBridge");

            UseCaseDepth.AssertDepth(jumped, UseCaseDepth.BRIDGE, "it on the bridge");
            m_Depth.AssertDrawn(UseCaseDepth.Somebody, UseCaseDepth.MiddleOf(jumped), "it over the deck");
        }
    }
}
