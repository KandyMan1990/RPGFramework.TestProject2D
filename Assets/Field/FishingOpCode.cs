using System.Collections.Generic;
using RPGFramework.Core.Memory;
using RPGFramework.Field;

namespace Test2D.Field
{
    // The game's own field opcodes, from GAME_BASE: the framework's are below. Every exported field holds these values, so
    // give each new opcode the next one, GAME_BASE + 1 and on, and never change or reuse one.
    internal enum FishingOpCode : ushort
    {
        [FieldOpCode("CAST_LINE", ArgumentLayout.Sequential, Summary = "Cast the fishing line, for HAS_FISH_BITTEN to ask about")]
        [Argument(0, "seconds", ArgumentType.Float, Description = "how long until a fish bites")]
        CastLine = FieldScriptOpCodeRanges.GAME_BASE,

        [FieldOpCode("HAS_FISH_BITTEN", ArgumentLayout.Sequential, Summary = "Read whether a fish has bitten since the line was cast")]
        [Argument(0, "bitten", ArgumentType.Variable, VariableWidth.Bool)]
        HasFishBitten = FieldScriptOpCodeRanges.GAME_BASE + 1
    }

    /// <summary>
    /// The game's own field opcodes, each value to the method that runs it. Bind it in the field scene's installer:
    /// <c>container.BindSingleton&lt;IFieldGameOpCodeDatabase, FishingOpCodeDatabase&gt;();</c>
    /// </summary>
    internal sealed class FishingOpCodeDatabase : IFieldGameOpCodeDatabase
    {
        private readonly FishingLine                            m_Line;
        private readonly Dictionary<ushort, FieldOpCodeHandler> m_Handlers;

        internal FishingOpCodeDatabase(FishingLine line)
        {
            m_Line     = line;
            m_Handlers = new Dictionary<ushort, FieldOpCodeHandler>
                         {
                             { (ushort)FishingOpCode.CastLine, CastLine },
                             { (ushort)FishingOpCode.HasFishBitten, HasFishBitten }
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
    }
}
