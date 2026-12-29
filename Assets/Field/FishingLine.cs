using UnityEngine;

namespace Test2D.Field
{
    /// <summary>
    /// When a fish bites, for the opcodes in <see cref="FishingOpCodeDatabase" />: something of the game's own that a script
    /// starts, then waits for by asking.
    /// </summary>
    internal sealed class FishingLine
    {
        private float m_BitesAt;

        internal FishingLine()
        {
            m_BitesAt = float.PositiveInfinity;
        }

        internal bool HasBitten => Time.time >= m_BitesAt;

        internal void Cast(float seconds)
        {
            m_BitesAt = Time.time + seconds;
        }
    }
}
