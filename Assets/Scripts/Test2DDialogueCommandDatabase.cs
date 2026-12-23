using System.Collections.Generic;
using RPGFramework.Core.Dialogue;

namespace Test2D
{
    /// <summary>The project's own dialogue commands, bound by its global installer.</summary>
    internal sealed class Test2DDialogueCommandDatabase : IDialogueCommandDatabase
    {
        private readonly Dictionary<string, IDialogueCommand> m_Commands;

        public Test2DDialogueCommandDatabase()
        {
            m_Commands = new Dictionary<string, IDialogueCommand> { { "Weather", new WeatherCommand() } };
        }

        IReadOnlyDictionary<string, IDialogueCommand> IDialogueCommandDatabase.Commands => m_Commands;
    }
}
