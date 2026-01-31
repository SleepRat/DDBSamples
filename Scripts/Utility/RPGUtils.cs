using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class RPGUtils
{
    public static bool RollD100(int passingInt)
    {
        int result = Random.Range(1, 101);
        if (passingInt >= result) return true;
        return false;
    }
    public static int Step(int value, int step, int reward) { return (value / step) * reward; }
    public static void PickWeightedItems(List<WeightedItem> possibleItems, int amount, List<Item> finalItems)
    {
        List<string> blacklist = GameManager.Instance.floorItems;
        for (int i = possibleItems.Count - 1; i >= 0; i--)
        {
            WeightedItem item = possibleItems[i];
            if (blacklist.Contains(item.item.Name)) possibleItems.Remove(item);
        }
        int added = 0;
        int totalWeights = possibleItems.Sum(item => item.weight);
        int randomWeight = Random.Range(0, totalWeights);
        int cumulative;
        while (added < amount && possibleItems.Count > 0)
        {
            cumulative = 0;
            randomWeight = Random.Range(0, totalWeights + 1);
            foreach (WeightedItem item in possibleItems)
            {
                cumulative += item.weight;
                if (randomWeight <= cumulative)
                {
                    if (item.item is SpellItemSO spell && spell.spell != null) finalItems.Add(ItemFactory.CreateSpellItem(spell.spell, spell));
                    else
                    {
                        finalItems.Add(ItemFactory.CreateNewItem(item.item));
                        blacklist.Add(item.item.Name);
                    }
                    possibleItems.Remove(item);
                    totalWeights = possibleItems.Sum(item => item.weight);
                    added++;
                    break;
                }
            }
        }
    }
}
