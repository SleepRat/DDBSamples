using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class EntityInventory : MonoBehaviour
{
    public List<Item> items = new List<Item>();
    public Vector2 goldMinMax;
    public int gold;
    public int maxItems = 10;

    public virtual void AddItem(ItemSO data, out Item item)
    {
        item = null;
        if (items.Count >= maxItems) return;
        item = ItemFactory.CreateNewItem(data);
        if (item == null) return;
        items.Add(item);
    }
    public virtual void RemoveItem(Item item)
    {
        if (items.Contains(item)) items.Remove(item);
    }
    public virtual void AddGold(int amount)
    {
        gold += amount;
    }
}