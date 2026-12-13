using RPGFramework.Core.Databases;
using RPGFramework.Core.Shops;

namespace StarterSample.Items
{
    /// <summary>
    /// What the game's shops sell beyond items and equipment, which Core sells itself: spells. Goods of another kind your
    /// game has join the list, each an <see cref="IGoodsProvider" />. Bound by the global installer.
    /// </summary>
    internal sealed class StarterGoodsProviderDatabase : IGoodsProviderDatabase
    {
        private readonly IGoodsProvider[] m_Providers;

        public StarterGoodsProviderDatabase(ISpellDatabaseLoader spells, ILearnedSpellStore learned)
        {
            m_Providers = new IGoodsProvider[] { new StarterSpellGoods(spells, learned) };
        }

        IGoodsProvider[] IGoodsProviderDatabase.Providers => m_Providers;
    }
}
