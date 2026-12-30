using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test2D.PlayModeTests.Depth
{
    /// <summary>
    /// UseCaseLayerScroll: talked to, `SCROLL_SCREEN_TO_POSITION` seven units to the left over a second, `WAIT_FOR_SCROLLING` and
    /// `ADD_MONEY 1`; Hills, beyond the ground's edge, follows half of what the camera moves.
    /// </summary>
    [PrebuildSetup("Test2D.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenTheViewScrollsPastALayer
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
        public IEnumerator ThenItMovesHalfAsFastAllTheWay()
        {
            yield return m_Depth.Shape.Enter(UseCaseField.DEPTH, 13);

            uint  before = UseCaseMovement.Money;
            float from   = UseCaseScreen.View().transform.position.x;

            yield return m_Depth.Input.Talk();

            while (UseCaseMovement.Money == before)
            {
                // The picture is the last frame's, and at seven units a second the layer has gone on a sixteenth of one since.
                m_Depth.AssertStripes(UseCaseScreen.View().transform.position.x / 2f, 11f, 0.2f);

                yield return Wait.Seconds(0.1f);
            }

            Assert.That(from - UseCaseScreen.View().transform.position.x, Is.EqualTo(7f).Within(0.1f), "the view seven units to the left");
            m_Depth.AssertStripes(UseCaseScreen.View().transform.position.x / 2f, 11f, 0.05f);
        }
    }
}
