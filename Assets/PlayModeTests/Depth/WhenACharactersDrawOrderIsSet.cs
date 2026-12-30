using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test2D.PlayModeTests.Depth
{
    /// <summary>
    /// UseCaseDrawOrder: a unit above the player, talked to, `SET_ENTITY_DRAW_ORDER 5` and `ADD_MONEY 1`.
    /// </summary>
    [PrebuildSetup("Test2D.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenACharactersDrawOrderIsSet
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
        public IEnumerator ThenItIsInFrontOfWhoIsBelow([Values(UseCaseField.DEPTH, UseCaseField.DEPTH_TILES)] string field)
        {
            yield return m_Depth.Shape.Enter(field, 4);

            uint    before  = UseCaseMovement.Money;
            Vector3 overlap = new Vector3(3.5f, -11.25f, 0f);

            m_Depth.AssertDrawn(UseCaseDepth.Player, overlap, "the player in front at first");

            yield return m_Depth.Input.Talk();
            yield return Wait.Until(() => UseCaseMovement.Money == before + 1, 2f, "talked to");
            yield return null;

            m_Depth.AssertDrawn(UseCaseDepth.Somebody, overlap, "the character in front once its order is set");
        }
    }
}
