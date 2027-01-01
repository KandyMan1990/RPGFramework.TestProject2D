using System.Collections.Generic;
using RPGFramework.Core.Memory;
using RPGFramework.Core.Store;
using RPGFramework.Field;

namespace Test2D.Field
{
    // The game's own field opcodes, from GAME_BASE: the framework's are below. Every exported field holds these values, so
    // give each new opcode the next one, GAME_BASE + 1 and on, and never change or reuse one.
    internal enum GameOpCode : ushort
    {
        [FieldOpCode("CAST_LINE", ArgumentLayout.Sequential, Summary = "Cast the fishing line, for HAS_FISH_BITTEN to ask about")]
        [Argument(0, "seconds", ArgumentType.Float, Description = "how long until a fish bites")]
        CastLine = FieldScriptOpCodeRanges.GAME_BASE,

        [FieldOpCode("HAS_FISH_BITTEN", ArgumentLayout.Sequential, Summary = "Read whether a fish has bitten since the line was cast")]
        [Argument(0, "bitten", ArgumentType.Variable, VariableWidth.Bool)]
        HasFishBitten = FieldScriptOpCodeRanges.GAME_BASE + 1,

        [FieldOpCode("RESTORE_MP", ArgumentLayout.Sequential, Summary = "Bring someone to their maximum MP")]
        [Argument(0, "who", ArgumentType.Members)]
        RestoreMp = FieldScriptOpCodeRanges.GAME_BASE + 2
    }

    /// <summary>
    /// The game's own field opcodes, each value to the method that runs it. Bind it in the field scene's installer:
    /// <c>container.BindSingleton&lt;IFieldGameOpCodeDatabase, GameOpCodeDatabase&gt;();</c>
    /// </summary>
    internal sealed class GameOpCodeDatabase : IFieldGameOpCodeDatabase
    {
        private readonly FishingLine                            m_Line;
        private readonly IPartyStore                            m_Party;
        private readonly PartyMp                                m_Mp;
        private readonly Dictionary<ushort, FieldOpCodeHandler> m_Handlers;

        internal GameOpCodeDatabase(FishingLine line, IPartyStore party, PartyMp mp)
        {
            m_Line     = line;
            m_Party    = party;
            m_Mp       = mp;
            m_Handlers = new Dictionary<ushort, FieldOpCodeHandler>
                         {
                             { (ushort)GameOpCode.CastLine, CastLine },
                             { (ushort)GameOpCode.HasFishBitten, HasFishBitten },
                             { (ushort)GameOpCode.RestoreMp, RestoreMp }
                         };
        }

        IReadOnlyDictionary<ushort, FieldOpCodeHandler> IFieldGameOpCodeDatabase.Handlers => m_Handlers;

        private void CastLine(FieldScriptContext context)
        {
            float seconds = context.ReadFloat();

            m_Line.Cast(seconds);
        }

        private void HasFishBitten(FieldScriptContext context)
        {
            FieldScriptDestination bitten = context.ReadDestination();

            context.WriteBool(bitten, m_Line.HasBitten);
        }

        private void RestoreMp(FieldScriptContext context)
        {
            int[] records = context.ReadMembers(m_Party);

            for (int i = 0; i < records.Length; i++)
            {
                m_Mp.Restore(records[i]);
            }
        }
    }
}
