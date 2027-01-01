using RPGFramework.Core;
using RPGFramework.Core.Memory;

namespace Test2D.Field
{
    /// <summary>
    /// The members' MP, for the opcodes in <see cref="GameOpCodeDatabase" />: fields of the game's own in <c>Roster</c>, which
    /// the framework knows nothing of.
    /// </summary>
    internal sealed class PartyMp
    {
        private const string MP     = "Mp";
        private const string MAX_MP = "MaxMp";

        private readonly IMemoryService     m_MemoryService;
        private readonly VariableDefinition m_Roster;
        private readonly int                m_Mp;
        private readonly int                m_MaxMp;

        internal PartyMp(IMemoryService memoryService, IVariableMap variableMap)
        {
            variableMap.TryGetVariable(CoreVariables.ROSTER, out VariableDefinition roster);

            m_MemoryService = memoryService;
            m_Roster        = roster;
            m_Mp            = roster.GetFieldOffset(MP);
            m_MaxMp         = roster.GetFieldOffset(MAX_MP);
        }

        /// <summary>Brings the member in a roster record to their maximum MP.</summary>
        internal void Restore(int record)
        {
            uint maximum = m_MemoryService.ReadUint(m_Roster.Bank, AddressOf(record, m_MaxMp));

            m_MemoryService.WriteUint(m_Roster.Bank, AddressOf(record, m_Mp), maximum);
        }

        private ushort AddressOf(int record, int field) => (ushort)(m_Roster.GetElementOffset(record) + field);
    }
}
