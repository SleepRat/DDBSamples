using System;
using UnityEngine;

public abstract class Item
{
    [Header("Data")]
    public ItemSO data;
    public string Name;
    public string Description;
    public string BaseDescription;
    public string ExtraDescription;
    public Sprite Icon;
    public ItemType Type;
    public StartClass ClassType;
    PlayerEntity player;
    [Header("Economy")]
    public int Cost;
    public int SellValue;
    [Header("Stacks")]
    public bool Stacks;
    public int CurrentStacks = 0;
    public int MaxStack;
    public float LB;
    [Header("Allowance")]
    public bool Equippable;
    public bool Enchantable;
    public bool Upgradable;
    [Header("Bonuses")]
    public int MaxEnchantments;
    public int EnchantChance;
    public int UpgradeChance;
    [Header("Instance")]
    public UIItem UI;
    public bool Discounted;
    public bool Enchanted;
    public int CurEnchantments;
    public bool Upgraded;
    public int CurUpgrades;
    public bool gaveHealth;
    protected int addedHealth;
    protected int spentHealth = 0;

    public Item(ItemSO data)
    {
        this.data = data;
        Name = data.Name;
        Icon = data.Icon;
        Type = data.Type;
        ClassType = data.ClassType;
        Cost = data.Cost;
        SellValue = (int)(Cost * .5f);
        Stacks = data.Stacks;
        CurrentStacks = 1;
        MaxStack = data.MaxStack;
        MaxEnchantments = data.MaxEnchantments;
        Enchantable = data.Enchantable;
        Upgradable = data.Upgradable;
        LB = data.LB;
        if (Type == ItemType.Weapon || Type == ItemType.Armor || Type == ItemType.Utility) Equippable = true;
        EnchantChance = GameManager.LuckStat;
        UpgradeChance = GameManager.LuckStat;
    }
    public void GetShopCost(bool discount)
    {
        int enchantmentGold = CurEnchantments * 15;
        int upgradeGold = CurUpgrades * 10;
        if (discount)
        {
            Discounted = true;
            Cost = (int)(Cost * .5f) + enchantmentGold + upgradeGold;
            SellValue = Cost;
        }
        else SellValue = Cost;
    }
    public void AddDiscount()
    {
        Discounted = true;
        Cost = (int)(Cost * .5f);
        SellValue = Cost;
    }
    public int GetBonusCost()
    {
        int enchantmentGold = CurEnchantments * 15;
        int upgradeGold = CurUpgrades * 10;
        float value = Discounted ? .5f : 1f;
        return (int)(data.Cost * value) + enchantmentGold + upgradeGold;
    }
    public int GetBonusSellValue()
    {
        int enchantmentGold = CurEnchantments * 15;
        int upgradeGold = CurUpgrades * 10;
        float value = Discounted ? .25f : .5f;
        return (int)(data.Cost * value) + enchantmentGold + upgradeGold;
    }
    public virtual void AddEnchantment(StatType type, int amount, PlayerEntity player) 
    {
        Enchanted = true;
        int originalCost = Cost;
        Cost = GetBonusCost();
        SellValue = GetBonusSellValue();
    }
    public virtual void AddUpgrade(int amount, PlayerEntity player) 
    {
        Upgraded = true;
        Cost = GetBonusCost();
        SellValue = GetBonusSellValue();
    }
    public virtual void GiveHealth(PlayerEntity player, int amount)
    {
        this.player = player;
        if (addedHealth == amount)
        {
            player.Stats.OnReceiveDamage += HandleHealth;
        }
        player.Stats.maxHealth += amount;
        player.Stats.health += amount - spentHealth;
        player.Stats.HealthBar.UpdateMax(player.Stats.maxHealth, player.Stats.health);
    }
    public void RemoveHealth(PlayerEntity player, int amount)
    {
        player.Stats.OnReceiveDamage -= HandleHealth;
        player.Stats.maxHealth -= amount;
        player.Stats.health -= amount - spentHealth;
        player.Stats.HealthBar.UpdateMax(player.Stats.maxHealth, player.Stats.health);
    }
    protected virtual void DisableHealth()
    {
        player.Stats.OnReceiveDamage -= DisableHealth;
        gaveHealth = true;
        player = null;
    }
    protected virtual void HandleHealth()
    {
        spentHealth = Mathf.Clamp(spentHealth + 1, 0, addedHealth);
        if (spentHealth == addedHealth)
        {
            player.Stats.OnReceiveDamage -= HandleHealth;
            gaveHealth = true;
            player = null;
        }
    }
}
