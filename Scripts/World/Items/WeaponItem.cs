
using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class WeaponItem : Item
{
    public WeaponItemSO weaponData;
    public WeaponType WeaponType;
    public SubWeaponType SubWeaponType;
    public WeaponSprite WeaponSprite;
    public AttackType AttackType;
    public List<ElementStatus> Elements = new List<ElementStatus>();
    public ElementType ActiveElements;
    public int MaxRange;
    public bool TwoHanded;
    public bool Reach;
    public bool Diagonal;
    public int AttackValue;
    public Vector2Int currentAV;

    public Dictionary<StatType, int> Stats = new Dictionary<StatType, int>();
    public List<StatBuff> StatPool;
    public Projectile Projectile;
    public Action OnWeaponEnchantment;

    public WeaponItem(WeaponItemSO data) : base(data)
    {
        weaponData = data;
        WeaponType = data.WeaponType;
        SubWeaponType = data.SubWeaponType;
        WeaponSprite = data.WeaponSprite;
        AttackType = data.AttackType;
        foreach (ElementStatus element in data.Elements)
        {
            ElementStatus newElement = new ElementStatus(element.element, element.duration, element.baseChance);
            AddElement(newElement);
        }
        ItemStats.CreateStats(data.StatPool, StatPool, data.StatAmount, data.GuarenteedStats, Stats);
        foreach (KeyValuePair<StatType, int> buff in Stats)
            Description += $") {EnumToString.StatTypeString(buff.Key)}: +{buff.Value}\n";

        Description += $"{data.ExtraDescription}";
        MaxRange = data.MaxRange;
        TwoHanded = data.TwoHanded;
        Reach = data.Reach;
        Diagonal = data.Diagonal;
        AttackValue = data.AttackValue;
        Projectile = data.Projectile;
        Description = data.ExtraDescription;
        if (Enchantable && RPGUtils.RollD100(EnchantChance))
        {
            CurEnchantments++;
            AddEnchantment(StatType.None, 1, null);
        }
        if (Enchantable && RPGUtils.RollD100(UpgradeChance))
        {
            CurUpgrades++;
            AddUpgrade(1, null);
        }
    }
    public void ChangeWeaponType(AttackType type)
    {
        AttackType = type;
        UIEquippableItem equippedUI = UI as UIEquippableItem;
        equippedUI.GetImmediateDescription();
    }
    public void AddElement(ElementStatus element)
    {
        ActiveElements |= element.element;
        Elements.Add(element);
    }
    public void RemoveElement(ElementType element)
    {
        ActiveElements &= ~element;
        for (int e = Elements.Count - 1; e >= 0; e--) if (Elements[e].element == element) Elements.RemoveAt(e);
    }
    public bool HasElement(ElementType element) { return (ActiveElements & element) != 0; }
    public override void AddEnchantment(StatType type, int amount, PlayerEntity player)
    {
        base.AddEnchantment(type, amount, player);
        List<StatBuff> added = null;
        if (type == StatType.None)
        {
            if (player != null)
            {
                ItemStats.AddStats(amount, weaponData.StatPool, Stats, out List<StatBuff> _added);
                added = new List<StatBuff>(_added);
            }
            else ItemStats.AddStats(amount, weaponData.StatPool, Stats);
        }
        else
        {
            if (Stats.ContainsKey(type)) Stats[type]++;
            else Stats.Add(type, amount);
            if (type == StatType.Health) addedHealth += amount;
        }
        if (added != null && player != null)
        {
            foreach (StatBuff stat in added)
            {
                player.Stats.AdjustStat(stat.StatType, stat.amount);
                player.PlayerStatus.UpdateStatUI();
            }
        }
        else if (player != null)
        {
            if (type == StatType.Health)
            {
                GiveHealth(player, amount);
                return;
            }
            player.Stats.AdjustStat(type, amount);
            player.PlayerStatus.UpdateStatUI();
        }
        foreach (KeyValuePair<StatType, int> buff in Stats)
            Description += $") {EnumToString.StatTypeString(buff.Key)}: +{buff.Value}\n";

        Description += $"{data.ExtraDescription}";
    }
    public override void AddUpgrade(int amount, PlayerEntity player)
    {
        base.AddUpgrade(amount, player);
        AttackValue += amount;
    }
}
