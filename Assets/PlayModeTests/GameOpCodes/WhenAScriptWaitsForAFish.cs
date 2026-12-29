using System.Collections;
using NUnit.Framework;
using RPGFramework.Core.Store;
using RPGFramework.Hashing;
using UnityEngine.TestTools;

namespace Test2D.PlayModeTests.GameOpCodes
{
    /// <summary>
    /// UseCaseFishing, by itself as the field loads: the game's `CAST_LINE 1`, its `HAS_FISH_BITTEN` asked each frame until it
    /// answers yes, `YIELD` between, then `ADD_ITEM GateKey 1`.
    /// </summary>
    [PrebuildSetup("Test2D.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAScriptWaitsForAFish
    {
        private const string BITTEN = "UseCaseFishBitten";
        private const string CATCH  = "GateKey";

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
        public IEnumerator ThenItGoesOnOnceOneBites()
        {
            yield return UseCaseGame.Enter(UseCaseField.GAME_OPCODES, 0);

            IInventoryStore inventory = UseCaseGame.Resolve<IInventoryStore>();
            ulong           item      = Fnv1a64.Hash(CATCH);

            Assert.That(UseCaseGame.ReadBool(BITTEN), Is.False, "no fish has bitten as the player takes over");
            Assert.That(inventory.GetItemCount(item), Is.EqualTo(0), "the script is still waiting");

            yield return Wait.Until(() => inventory.GetItemCount(item) == 1, 5f, "the script went on");

            Assert.That(UseCaseGame.ReadBool(BITTEN), Is.True, "the answer it went on at");
        }
    }
}
