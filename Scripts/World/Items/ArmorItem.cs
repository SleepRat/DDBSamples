using System.Collections.Generic;
using UnityEngine;

public class ArmorItem : Item
{
    ArmorItemSO armorData;
    public ArmorType ArmorType;
    public Sprite ArmorSprite;
    public bool enchanted;
    public Dictionary<StatType, int> Stats = new Dictionary<StatType, int>();
    public List<StatBuff> StatPool;
    public List<StatusResistance> Resistances = new List<StatusResistance>();
    public List<StatusResistance> ResistancePool;
    

    public ArmorItem(ArmorItemSO data) : base(data)
    {
        armorData = data;
        ArmorType = data.ArmorType;
        ArmorSprite = data.ArmorSprite;
        ItemStats.CreateStats(data.StatPool, StatPool, data.StatAmount, data.GuarenteedStats, Stats);
        ItemStats.CreateResistances(data.ResistancePool, ResistancePool, data.ResistanceAmount, data.GuarenteedResistance, Resistances);

        foreach (KeyValuePair<StatType, int> buff in Stats)
            Description += $") {EnumToString.StatTypeString(buff.Key)}: +{buff.Value}\n";
        foreach(StatusResistance resist in Resistances)
            Description += $") GRANTS {EnumToString.StatusResistanceString(resist)} RESIST\n";
        Description += $"{data.ExtraDescription}";

        if (Stats.ContainsKey(StatType.Health)) addedHealth = Stats[StatType.Health];
        if (Enchantable && RPGUtils.RollD100(EnchantChance))
        {
            CurEnchantments++;
            AddEnchantment(StatType.None, 1, null);
        }
        if (Upgradable && RPGUtils.RollD100(UpgradeChance))
        {
            CurUpgrades++;
            AddUpgrade(1, null);
        }
    }
    public void UpdateStatDescription()
    {
        Description = "";
        foreach (KeyValuePair<StatType, int> buff in Stats)
            Description += $") {EnumToString.StatTypeString(buff.Key)}: +{buff.Value}\n";
        foreach (StatusResistance resist in Resistances)
            Description += $") GRANTS {EnumToString.StatusResistanceString(resist)} RESIST\n";
        Description += $"{data.ExtraDescription}";
    }
    public override void AddEnchantment(StatType type, int amount, PlayerEntity player)
    {
        base.AddEnchantment(type, amount, player);
        List<StatBuff> added = null;
        if (type == StatType.None)
        {
            if (player != null)
            {
                ItemStats.AddStats(amount, armorData.StatPool, Stats, out List<StatBuff> _added);
                added = new List<StatBuff>(_added);
            }
            else ItemStats.AddStats(amount, armorData.StatPool, Stats);
        }
        else
        {
            if (Stats.ContainsKey(type)) Stats[type] += amount;
            else Stats.Add(type, amount);
            if (type == StatType.Health) addedHealth += amount;
        }
        UpdateStatDescription();
        if (added != null && player != null)
        {
            foreach(StatBuff stat in added)
            {
                player.Stats.AdjustStat(stat.StatType, stat.amount);
                player.PlayerStatus.UpdateStatUI();
            }
        }
        else if (player != null)
        {
            if (type == StatType.Health)
            {
                Debug.Log($"-Giving Health!");
                GiveHealth(player, amount);
                return;
            }
            player.Stats.AdjustStat(type, amount);
            player.PlayerStatus.UpdateStatUI();
        }
    }
    public override void AddUpgrade(int amount, PlayerEntity player)
    {
        base.AddUpgrade(amount, player);
        if (Stats.ContainsKey(StatType.Defense))
        {
            Stats[StatType.Defense] += amount;
            if (player != null) player.Stats.AdjustStat(StatType.Defense, amount);
        }
        if (Stats.ContainsKey(StatType.MagDefense))
        {
            Stats[StatType.MagDefense] += amount;
            if (player != null) player.Stats.AdjustStat(StatType.MagDefense, amount);
        }
        UpdateStatDescription();
    }
}
