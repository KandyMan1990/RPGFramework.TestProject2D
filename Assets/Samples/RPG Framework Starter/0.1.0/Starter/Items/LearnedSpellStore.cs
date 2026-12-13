using RPGFramework.Core;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;

namespace StarterSample.Items
{
    /// <summary>The spells each member has learned: each roster record's <c>Spell</c>, as many places as the variable map gives it.</summary>
    internal interface ILearnedSpellStore
    {
        /// <summary>How many places a member has to learn spells in.</summary>
        int PlaceCount { get; }

        /// <summary>The spell learned in a place, by its name's hash; 0 for none.</summary>
        ulong GetSpell(int record, int place);

        /// <summary>Whether a member does not know a spell and has a place to learn it in.</summary>
        bool CanLearn(int record, ulong spell);

        /// <summary>Teaches a member a spell they can learn, in their first free place.</summary>
        void Learn(int record, ulong spell);
    }

    /// <summary><see cref="ILearnedSpellStore" /> over the variable map's roster. Bound by the global installer.</summary>
    internal sealed class LearnedSpellStore : ILearnedSpellStore
    {
        private const string SPELL      = "Spell";
        private const int    SPELL_SIZE = 8;

        private readonly IMemoryService     m_MemoryService;
        private readonly VariableDefinition m_Roster;
        private readonly int                m_SpellOffset;
        private readonly int                m_PlaceCount;

        public LearnedSpellStore(IMemoryService memoryService, IVariableMap variableMap)
        {
            variableMap.TryGetVariable(CoreVariables.ROSTER, out VariableDefinition roster);

            m_MemoryService = memoryService;
            m_Roster        = roster;
            m_SpellOffset   = roster.GetFieldOffset(SPELL);
            m_PlaceCount    = CountPlaces(roster);
        }

        int ILearnedSpellStore.PlaceCount => m_PlaceCount;

        ulong ILearnedSpellStore.GetSpell(int record, int place) => SpellIn(record, place);

        bool ILearnedSpellStore.CanLearn(int record, ulong spell) => FindPlace(record, spell) < 0 && FindPlace(record, 0) >= 0;

        void ILearnedSpellStore.Learn(int record, ulong spell)
        {
            int place = FindPlace(record, 0);

            m_MemoryService.WriteUlong(MemoryBank.Persistent, Address(record, place), spell);
        }

        // The first place holding the spell, 0 for a free one; -1 for none.
        private int FindPlace(int record, ulong spell)
        {
            for (int i = 0; i < m_PlaceCount; i++)
            {
                if (SpellIn(record, i) == spell)
                {
                    return i;
                }
            }

            return -1;
        }

        private ulong SpellIn(int record, int place) => m_MemoryService.ReadUlong(MemoryBank.Persistent, Address(record, place));

        private ushort Address(int record, int place) => (ushort)(m_Roster.GetElementOffset(record) + m_SpellOffset + place * SPELL_SIZE);

        private static int CountPlaces(VariableDefinition roster)
        {
            for (int i = 0; i < roster.Fields.Count; i++)
            {
                if (roster.Fields[i].Name == SPELL)
                {
                    return roster.Fields[i].Count;
                }
            }

            return 0;
        }
    }
}
