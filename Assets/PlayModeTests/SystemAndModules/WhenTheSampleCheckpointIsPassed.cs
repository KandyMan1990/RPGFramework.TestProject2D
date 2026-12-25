using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test2D.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// The 2D Field Sample's SampleField, entered by its gateway: Checkpoint, an area whose leave script runs `AUTOSAVE`,
    /// walked through to the left.
    /// </summary>
    [PrebuildSetup("Test2D.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenTheSampleCheckpointIsPassed
    {
        private UseCaseInput     m_Input;
        private UseCaseAutosaves m_Autosaves;

        [SetUp]
        public void SetUp()
        {
            m_Input     = new UseCaseInput();
            m_Autosaves = new UseCaseAutosaves();
        }

        [TearDown]
        public void TearDown()
        {
            m_Autosaves.PutBack();
            m_Input.TearDown();
        }

        [UnityTest]
        public IEnumerator ThenTheGameIsAutosaved()
        {
            yield return UseCaseGame.Enter(UseCaseProject.STARTING_FIELD, 1);

            Assert.That(UseCaseAutosaves.IsWritten(UseCaseAutosaves.FIRST), Is.False, "nothing autosaved as the field was entered");

            m_Input.Hold(m_Input.Keyboard.aKey);

            yield return Wait.Until(() => UseCaseAutosaves.IsWritten(UseCaseAutosaves.FIRST), 8f, "the player walked out of the checkpoint and the game autosaved");

            m_Input.Release(m_Input.Keyboard.aKey);
        }
    }
}
