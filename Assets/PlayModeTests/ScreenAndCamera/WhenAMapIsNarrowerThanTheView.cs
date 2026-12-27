using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test2D.PlayModeTests.ScreenAndCamera
{
    /// <summary>
    /// UseCaseMovement, its map 40 across and 38 up, on a screen of 32 by 9, which shows 42 across and 12 up: the player low on
    /// the map and then high.
    /// </summary>
    [PrebuildSetup("Test2D.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAMapIsNarrowerThanTheView
    {
        private const int   LOW_SPAWN  = 8;
        private const int   HIGH_SPAWN = 26;
        private const float LOW        = -6.5f;
        private const float HIGH       = 11.5f;
        private const float NEAR       = 0.1f;

        private UseCaseInput m_Input;
        private UseCaseShape m_Shape;

        [SetUp]
        public void SetUp()
        {
            m_Input = new UseCaseInput();
            m_Shape = new UseCaseShape(3840, 1080);
        }

        [TearDown]
        public void TearDown()
        {
            m_Shape.Restore();
            m_Input.TearDown();
        }

        [UnityTest]
        public IEnumerator ThenTheCameraStillFollowsUpAndDown()
        {
            yield return m_Shape.Enter(UseCaseField.MOVEMENT, LOW_SPAWN);
            yield return Wait.Until(() => IsNear(UseCaseScreen.View().transform.position.y, LOW), 2f, "the view as low as the player");

            yield return m_Shape.Enter(UseCaseField.MOVEMENT, HIGH_SPAWN);
            yield return Wait.Until(() => IsNear(UseCaseScreen.View().transform.position.y, HIGH), 2f, "the view as high as the player");
        }

        [UnityTest]
        public IEnumerator ThenTheMapIsInTheMiddle()
        {
            yield return m_Shape.Enter(UseCaseField.MOVEMENT, LOW_SPAWN);
            yield return Wait.Until(() => IsNear(UseCaseScreen.View().transform.position.x, 0f), 2f, "the map in the middle of the view");
        }

        private static bool IsNear(float a, float b)
        {
            return a > b - NEAR && a < b + NEAR;
        }
    }
}
