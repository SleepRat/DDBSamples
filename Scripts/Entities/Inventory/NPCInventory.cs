using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class NPCInventory : EntityInventory
{
    [SerializeField] int goldChance;
    [SerializeField] int dropChance;
    [Header("Weapon")]
    [SerializeField] bool canEquipItems;
    [SerializeField] WeaponItemSO startingWeapon;

    [Header("References")]
    public NPCEntity Brain;
    [SerializeField] EnemyLootTable lootTable;

    [SerializeField] Vector2Int startMinMax;
    public bool lucky;


    private void Start()
    {
        BeginInventory();
        if(startingWeapon) EquipWeapon();
    }
    void BeginInventory() //Starting inventory
    {
        gold = Random.Range(goldMinMax.x, goldMinMax.y + 1);
        if (RPGUtils.RollD100(GameManager.LuckStat))
        {
            gold += Random.Range(1, goldMinMax.y + 1);
            lucky = true;
        }
        if (lootTable.Loot.Count == 0) return;
        int amount = Random.Range(startMinMax.x, startMinMax.y + 1);
        bool luckAdded = RPGUtils.RollD100(GameManager.LuckStat);
        if (luckAdded)
        {
            lucky = true;
            amount += 1;
        }
        if (amount == 0) return;

        List<WeightedItem> possibleItems = new List<WeightedItem>(lootTable.Loot);
        int totalWeights = possibleItems.Sum(item => item.weight);
        int randomWeight;
        int added = 0;
        int cumulative;
        while (added < amount && possibleItems.Count > 0)
        {
            cumulative = 0;
            randomWeight = Random.Range(0, totalWeights+1);
            foreach (WeightedItem _item in possibleItems)
            {
                cumulative += _item.weight;
                if (randomWeight < cumulative)
                {
                    if (!luckAdded && !RPGUtils.RollD100(dropChance)) { added++; break; }
                    luckAdded = false;
                    AddItem(_item.item, out Item item);
                    possibleItems.Remove(_item);
                    totalWeights = possibleItems.Sum(item => item.weight);
                    added++;
                    break;
                }
            }
        }        
    }
    void EquipWeapon()
    {
        if (startingWeapon)
        {
            AddItem(startingWeapon, out Item item);
            TryEquip(item);
            RemoveItem(item);
        }
    }
    void TryEquip(Item item)
    {
        ItemType type = item.Type;
        switch (type)
        {
            case ItemType.Weapon:
                WeaponItem weapon = (WeaponItem)item;
                if (equipment.mainHand == null) { equipment.Equip(item); break; }
                WeaponItem equippedWeapon = equipment.mainHand;
                if (weapon.AttackValue > equippedWeapon.AttackValue && equipment.CanEquip(item)) equipment.Equip(item);
                    break;
            case ItemType.Utility:
                UtilityItem utility = (UtilityItem)item;
                if(utility.UtilityType == UtilityType.Spellbook && Brain.HasNPCTrait(NPCTrait.MagicUser))
                    equipment.Equip(item); 
                else if (equipment.utility == null) equipment.Equip(item);  
                break;
            case ItemType.Armor:
                ArmorItem armor = (ArmorItem)item;
                switch (armor.ArmorType)
                {
                    case ArmorType.Helmet:
                        if (equipment.helmet == null) equipment.Equip(item);
                        break;
                    case ArmorType.Torso:
                        if (equipment.torso == null) equipment.Equip(item);
                        break;
                    case ArmorType.Legs:
                        if (equipment.legs == null) equipment.Equip(item);
                        break;
                    case ArmorType.Ring:
                        if (equipment.Rings.Count < 2) equipment.Equip(item);
                        break;
                }
                break;
            default:
                break;
        }
    }
}