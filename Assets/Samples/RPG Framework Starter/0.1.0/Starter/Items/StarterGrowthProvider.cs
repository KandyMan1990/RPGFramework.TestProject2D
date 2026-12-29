using RPGFramework.Core.Equipment;
using RPGFramework.Core.Levels;
using RPGFramework.Core.Store;
using RPGFramework.Hashing;

namespace StarterSample.Items
{
    /// <summary>
    /// What growing means in the Starter: a level raises a member's <c>Attack</c> and <c>Defence</c>, which their equipment
    /// works out from it, and teaches the Mage Ember at level 2, which the player is told of. A game wanting what each level
    /// teaches as data keeps it in a database of its own. It has no points but experience. Bound by the global installer.
    /// </summary>
    internal sealed class StarterGrowthProvider : IGrowthProvider
    {
        private const string SHEET       = "Spells";
        private const int    EMBER_LEVEL = 2;

        private readonly IPartyStore        m_Party;
        private readonly IEquipmentProvider m_Equipment;
        private readonly ILearnedSpellStore m_Learned;
        private readonly ulong              m_Mage;
        private readonly ulong              m_Ember;
        private readonly ulong              m_EmberLearnt;

        public StarterGrowthProvider(IPartyStore party, IEquipmentProvider equipment, ILearnedSpellStore learned)
        {
            m_Party       = party;
            m_Equipment   = equipment;
            m_Learned     = learned;
            m_Mage        = Fnv1a64.Hash("Mage");
            m_Ember       = Fnv1a64.Hash("Ember");
            m_EmberLearnt = Fnv1a64.Hash(SHEET + "/EmberLearnt");
        }

        ulong[] IGrowthProvider.Sheets => new[] { Fnv1a64.Hash(SHEET) };

        ulong[] IGrowthProvider.OnLevelGained(int record, int level)
        {
            m_Equipment.Refresh(record);

            if (level != EMBER_LEVEL || m_Party.GetCharacter(record) != m_Mage || !m_Learned.CanLearn(record, m_Ember))
            {
                return null;
            }

            m_Learned.Learn(record, m_Ember);

            return new[] { m_EmberLearnt };
        }

        Growth IGrowthProvider.AddPoints(int record, ulong points, uint amount) => default;

        uint IGrowthProvider.GetToNext(int record, ulong points) => 0;
    }
}
