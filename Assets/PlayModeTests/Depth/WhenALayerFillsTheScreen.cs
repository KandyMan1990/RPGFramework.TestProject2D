using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test2D.PlayModeTests.Depth
{
    /// <summary>
    /// Hills, beyond the ground's edge: a layer two units wide repeated across, put down for a camera over the middle of the
    /// field and following half of what it moves, on screens of three shapes.
    /// </summary>
    [PrebuildSetup("Test2D.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenALayerFillsTheScreen
    {
        private UseCaseDepth m_Depth;

        [TearDown]
        public void TearDown()
        {
            m_Depth.TearDown();
        }

        [UnityTest]
        public IEnumerator ThenItIsWhereItFollowedTheCameraTo([Values(1080, 1920, 2560)] int width)
        {
            m_Depth = new UseCaseDepth(width, width > 1080 ? 1080 : 1920);

            yield return m_Depth.Shape.Enter(UseCaseField.DEPTH, 11);

            m_Depth.AssertStripes(UseCaseScreen.View().transform.position.x / 2f, 11f, 0.05f);
        }
    }
}
