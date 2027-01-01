using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test2D.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// As <see cref="WhenAnotherPartyIsPlayed" />, tile by tile.
    /// </summary>
    [PrebuildSetup("Test2D.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAnotherPartyIsPlayedOnTiles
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
        public IEnumerator ThenItStandsWhereTheOtherStood()
        {
            yield return UseCaseGame.Enter(UseCaseParties.TILES, 2);

            Vector3 stood = UseCaseParties.First.position;

            yield return m_Input.Talk();

            yield return Wait.Until(() => UseCaseParties.Found == UseCaseParties.ThirdCharacter, 5f, "the third leads");

            Assert.That(UseCaseParties.Active, Is.EqualTo(1), "the party being played");
            Assert.That(UseCaseMovement.Apart(UseCaseParties.Third, stood), Is.LessThan(0.1f), "how far the third is from where the leader stood");
            Assert.That(UseCaseMovement.IsShown(UseCaseParties.Third), Is.True, "the third is seen");
            Assert.That(UseCaseMovement.IsShown(UseCaseParties.First), Is.False, "the leader is seen");
            Assert.That(UseCaseMovement.IsShown(UseCaseParties.Second), Is.False, "the second is seen");
        }

        [UnityTest]
        public IEnumerator ThenItTakesThePlayersInput()
        {
            yield return UseCaseGame.Enter(UseCaseParties.TILES, 2);

            Vector3 stood = UseCaseParties.First.position;

            yield return m_Input.Talk();

            yield return Wait.Until(() => UseCaseParties.Found == UseCaseParties.ThirdCharacter, 5f, "the third leads");

            m_Input.Hold(m_Input.Keyboard.dKey);

            yield return Wait.Until(() => UseCaseMovement.Apart(UseCaseParties.Third, stood) > 0.5f, 5f, "the third walked off");
        }
    }
}
