using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test2D.PlayModeTests.Movement
{
    /// <summary>
    /// UseCaseRunningDisabled's spawn point on tiles, a long way open to its left, with left and Shift held, which runs, so
    /// a tile is not a whole number of frames.
    /// </summary>
    [PrebuildSetup("Test2D.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenThePlayerRunsAcrossTiles
    {
        private const float TOLERANCE = 0.001f;

        private UseCaseInput m_Input;

        [SetUp]
        public void SetUp()
        {
            m_Input = new UseCaseInput();
        }

        [TearDown]
        public void TearDown()
        {
            Time.captureDeltaTime = 0f;

            m_Input.TearDown();
        }

        [UnityTest]
        public IEnumerator ThenEveryFrameTakesItAsFar([Values(30, 144)] int framesASecond)
        {
            yield return UseCaseGame.Enter(UseCaseField.MOVEMENT_TILES, 28);

            Transform player = UseCaseMovement.Body("Player0");

            Time.captureDeltaTime = 1f / framesASecond;

            m_Input.Hold(m_Input.Keyboard.leftShiftKey);
            m_Input.Hold(m_Input.Keyboard.aKey);

            for (int i = 0; i < framesASecond / 5; i++)
            {
                yield return null;
            }

            Vector3 last     = player.position;
            float   shortest = float.MaxValue;
            float   longest  = 0f;

            for (int i = 0; i < framesASecond / 2; i++)
            {
                yield return null;

                float step = UseCaseMovement.Apart(player, last);

                shortest = Mathf.Min(shortest, step);
                longest  = Mathf.Max(longest, step);
                last     = player.position;
            }

            m_Input.Release(m_Input.Keyboard.leftShiftKey);
            m_Input.Release(m_Input.Keyboard.aKey);

            Assert.That(shortest, Is.GreaterThan(TOLERANCE), "a frame it stood still in");
            Assert.That(longest - shortest, Is.LessThan(TOLERANCE), "the longest frame's step over the shortest's");
        }
    }
}
