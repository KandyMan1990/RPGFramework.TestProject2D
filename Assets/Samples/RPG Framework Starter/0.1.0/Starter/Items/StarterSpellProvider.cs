using RPGFramework.Core;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;
using RPGFramework.Core.Spells;
using RPGFramework.Core.Store;
using RPGFramework.Hashing;

namespace StarterSample.Items
{
    /// <summary>
    /// Spells learned and paid for in MP: each roster record's learned spells, its <c>Spell</c>, listed in the order
    /// learned, a place each, the cost of a cast its number. A standing member with the MP can cast one, which costs that
    /// much. A game wanting its costs as data keeps them in a database of its own, by the spell's hash. Bound by the
    /// global installer.
    /// </summary>
    internal sealed class StarterSpellProvider : ISpellProvider
    {
        private const string SPELL      = "Spell";
        private const string MP         = "Mp";
        private const int    SPELL_SIZE = 8;

        private readonly IMemoryService     m_MemoryService;
        private readonly IHitPointStore     m_HitPoints;
        private readonly VariableDefinition m_Roster;
        private readonly int                m_SpellOffset;
        private readonly int                m_SpellCount;
        private readonly int                m_MpOffset;
        private readonly ulong              m_Mend;
        private readonly ulong              m_Soothe;
        private readonly ulong              m_Ember;

        public StarterSpellProvider(IMemoryService memoryService, IVariableMap variableMap, IHitPointStore hitPoints)
        {
            variableMap.TryGetVariable(CoreVariables.ROSTER, out VariableDefinition roster);

            m_MemoryService = memoryService;
            m_HitPoints     = hitPoints;
            m_Roster        = roster;
            m_SpellOffset   = roster.GetFieldOffset(SPELL);
            m_SpellCount    = SpellCount(roster);
            m_MpOffset      = roster.GetFieldOffset(MP);
            m_Mend          = Fnv1a64.Hash("Mend");
            m_Soothe        = Fnv1a64.Hash("Soothe");
            m_Ember         = Fnv1a64.Hash("Ember");
        }

        int ISpellProvider.GetPlaceCount(int record)
        {
            int places = 0;

            for (int i = 0; i < m_SpellCount; i++)
            {
                if (SpellAt(record, i) != 0)
                {
                    places++;
                }
            }

            return places;
        }

        ulong ISpellProvider.GetSpell(int record, int place) => SpellIn(record, place);

        int ISpellProvider.GetNumber(int record, int place) => CostOf(SpellIn(record, place));

        bool ISpellProvider.CanCast(int record, int place)
        {
            ulong spell = SpellIn(record, place);

            return spell != 0 && m_HitPoints.GetHitPoints(record) > 0 && MpOf(record) >= CostOf(spell);
        }

        void ISpellProvider.Spend(int record, int place)
        {
            uint mp = MpOf(record) - (uint)CostOf(SpellIn(record, place));

            m_MemoryService.WriteUint(MemoryBank.Persistent, MpAddress(record), mp);
        }

        // The place-th learned spell, the unlearned slots between them skipped.
        private ulong SpellIn(int record, int place)
        {
            int seen = 0;

            for (int i = 0; i < m_SpellCount; i++)
            {
                ulong spell = SpellAt(record, i);

                if (spell == 0)
                {
                    continue;
                }

                if (seen == place)
                {
                    return spell;
                }

                seen++;
            }

            return 0;
        }

        private int CostOf(ulong spell)
        {
            if (spell == m_Mend)
            {
                return 4;
            }

            if (spell == m_Soothe)
            {
                return 10;
            }

            return spell == m_Ember ? 3 : 0;
        }

        private ulong SpellAt(int record, int index)
        {
            return m_MemoryService.ReadUlong(MemoryBank.Persistent, (ushort)(m_Roster.GetElementOffset(record) + m_SpellOffset + index * SPELL_SIZE));
        }

        private uint MpOf(int record) => m_MemoryService.ReadUint(MemoryBank.Persistent, MpAddress(record));

        private ushort MpAddress(int record) => (ushort)(m_Roster.GetElementOffset(record) + m_MpOffset);

        private static int SpellCount(VariableDefinition roster)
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
