using System.Text;
using RPGFramework.Core;
using RPGFramework.Core.Memory;
using RPGFramework.Core.Spells;
using RPGFramework.Core.Store;
using RPGFramework.Hashing;

namespace Test2D.PlayModeTests
{
    /// <summary>
    /// The spells of UseCaseItemUse's members, as the Magic menu's tests use them: learned, and paid for in MP. A new game
    /// teaches the leader Mend, Soothe and Ember and the second member, whom the use case knocks out, Mend, every member
    /// on 30 MP. Mend costs 4 and heals 60; Ember is a battle's alone.
    /// </summary>
    internal static class UseCaseSpells
    {
        internal const int MEND_ROW  = 0;
        internal const int EMBER_ROW = 2;

        // The second member joined, whom the use case leaves out of the party.
        internal const int SECOND = 1;

        // The leader on 1 HP after Mend's 60.
        internal const uint HEALED = 61;

        // What the leader has to cast Mend with, before a cast and after one: their MP.
        internal const int MEND_LEFT       = 30;
        internal const int MEND_LEFT_AFTER = 26;

        private const string MP = "Mp";

        private static ISpellProvider Provider => UseCaseGame.Resolve<ISpellProvider>();

        /// <summary>What the leader has to cast Mend with.</summary>
        internal static int MendLeft() => (int)UseCaseGame.ReadUint(CoreVariables.ROSTER, UseCaseItems.LEADER, MP);

        /// <summary>The leader's MP spent, so they can cast nothing.</summary>
        internal static void SpendLeadersMp()
        {
            UseCaseGame.Resolve<IVariableMap>().TryGetVariable(CoreVariables.ROSTER, out VariableDefinition roster);

            int address = roster.GetElementOffset(UseCaseItems.LEADER) + roster.GetFieldOffset(MP);

            UseCaseGame.Resolve<IMemoryService>().WriteUint(roster.Bank, (ushort)address, 0);
        }

        /// <summary>The second member put in the party after the leader, the Magic menu moving between the party alone.</summary>
        internal static void AddSecondToParty()
        {
            IPartyStore party = UseCaseGame.Resolve<IPartyStore>();

            party.AddToParty(party.GetCharacter(SECOND));
        }

        /// <summary>Whether a roster record's member has learned a spell, by its name.</summary>
        internal static bool Knows(int record, string spell)
        {
            ISpellProvider provider = Provider;
            ulong          name     = Fnv1a64.Hash(spell);

            for (int place = 0; place < provider.GetPlaceCount(record); place++)
            {
                if (provider.GetSpell(record, place) == name)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>The number each place of a roster record's list shows, an empty place's empty, joined by commas.</summary>
        internal static string NumbersOf(int record)
        {
            ISpellProvider provider = Provider;
            StringBuilder  numbers  = new StringBuilder();

            for (int place = 0; place < provider.GetPlaceCount(record); place++)
            {
                if (place > 0)
                {
                    numbers.Append(',');
                }

                if (provider.GetSpell(record, place) != 0)
                {
                    numbers.Append(provider.GetNumber(record, place));
                }
            }

            return numbers.ToString();
        }
    }
}
