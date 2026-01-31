using UnityEngine;

public static class ItemFactory 
{
    public static Item CreateNewItem(ItemSO data)
    {
        ItemType type = data.Type;
        switch (type)
        {
            case ItemType.Weapon:
                WeaponItemSO weaponData = data as WeaponItemSO;
                return new WeaponItem(weaponData);
            case ItemType.Utility:
                UtilityItemSO utilityData = data as UtilityItemSO;
                return new UtilityItem(utilityData);
            case ItemType.Armor:
                ArmorItemSO armorData = data as ArmorItemSO;
                return new ArmorItem(armorData);
            case ItemType.Consumable:
                ConsumableItemSO consumableData = data as ConsumableItemSO;
                return GetConsumable(consumableData);
            case ItemType.Junk:
                JunkItemSO junkData = data as JunkItemSO;
                return new JunkItem(junkData);
            case ItemType.Spell:
                SpellItemSO spellData = data as SpellItemSO;
                return new SpellItem(spellData);
            default: return null;
        }
    }
    public static SpellItem CreateSpellItem(AbilitySO spellSO, SpellItemSO data)
    {
        SpellItem spell = new SpellItem(spellSO, data);
        return spell;
    }
    static ConsumableItem GetConsumable(ConsumableItemSO data)
    {
        if (data.consumableType == ConsumableType.Usuable)
        {
            switch (data.Name)
            {
                case "ARMOR KIT": return new ArmorKit(data);
                case "BANDAGE": return new Bandage(data);
                case "PANACEA": return new Panacea(data);
                case "CAVE MILK": return new CaveMilk(data);
                case "WHETSTONE": return new Whetstone(data);
                default: Debug.LogWarning($"Item Factory does not contain {data.Name}"); return null;
            }
        }
        else if (data.consumableType == ConsumableType.Restoration) return new RestorationPotion(data);
        else if (data.consumableType == ConsumableType.Stat) return new StatPotion(data);
        else if (data.consumableType == ConsumableType.Rune) return new Runestone(data);
        Debug.LogWarning($"Item {data.Name} cant return consumable type!");
        return null;
    }
}
