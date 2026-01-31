using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ShopKeeper : Keeper
{
    protected override void PopulateShop()
    {
        foreach (ItemSO item in data.PermanentInventory)
        {
            Item instance = ItemFactory.CreateNewItem(item);
            inventory.Add(instance);
        }

        int amount = Random.Range(minMaxItems.x, minMaxItems.y + 1);
        if (RPGUtils.RollD100(GameManager.LuckStat))
        {
            lucky = true;
            amount += 1;
        }
        if (possibleItems.Count == 0 && minMaxItems.x > 0) return; 
        if (GameManager.playerEntity != null)
        {
            if (GameManager.playerEntity.Stats.HasTrait(Trait.ClassVoucher) && classItems > 0)
            {
                List<WeightedItem> possibleClassItems = new List<WeightedItem>();
                StartClass playerClass = CharacterCreationManager.playerClass;
                foreach (WeightedItem item in possibleItems.Where(item => item.item.ClassType == playerClass)) possibleClassItems.Add(item);
                if (possibleClassItems.Count > classItems)
                {
                    RPGUtils.PickWeightedItems(possibleClassItems, classItems, inventory);
                    amount -= classItems;
                }
            }
        }
        if (amount > 0) RPGUtils.PickWeightedItems(possibleItems, amount, inventory);
        foreach(Item item in inventory) item.GetShopCost(discount);
    }
}
