using System;
using System.Threading.Tasks;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Shops;
using UnityEngine;

namespace StarterSample.Items
{
    /// <summary>
    /// Spells sold to one member at a time, who learns the one bought: a member can take one they do not know, with a free
    /// place to learn it in. No shop takes one back.
    /// </summary>
    internal sealed class StarterSpellGoods : IGoodsProvider
    {
        private readonly ISpellDatabaseLoader m_Loader;
        private readonly ILearnedSpellStore   m_Learned;

        private ISpellDatabase m_Spells;

        internal StarterSpellGoods(ISpellDatabaseLoader loader, ILearnedSpellStore learned)
        {
            m_Loader  = loader;
            m_Learned = learned;
            m_Spells  = null;
        }

        ulong IGoodsProvider.Source => GoodsSources.Spells;

        GoodsPurchase IGoodsProvider.Purchase => GoodsPurchase.Member;

        string[] IGoodsProvider.SheetNames => m_Spells.SheetNames;

        async Task IGoodsProvider.LoadAsync()
        {
            m_Spells = await m_Loader.LoadAsync();
        }

        void IGoodsProvider.Unload()
        {
            m_Spells = null;
        }

        bool IGoodsProvider.TryGetDefinition(ulong goods, out IGoodsDefinition definition)
        {
            bool found = m_Spells.TryGetDefinition(goods, out SpellDefinition spell);

            definition = spell;

            return found;
        }

        Sprite IGoodsProvider.GetKindIcon(ulong kind) => null;

        int IGoodsProvider.GetCount(ulong goods) => 0;

        int IGoodsProvider.GetRoom(ulong goods, int record) => m_Learned.CanLearn(record, goods) ? 1 : 0;

        void IGoodsProvider.Add(ulong goods, int record, int count)
        {
            m_Learned.Learn(record, goods);
        }

        ulong[] IGoodsProvider.GetCarried() => Array.Empty<ulong>();
    }
}
