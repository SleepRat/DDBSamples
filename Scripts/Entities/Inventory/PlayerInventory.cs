using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerInventory : EntityInventory, IScrollHandler
{
    [Header("References")]
    public PlayerEntity Brain;
    [SerializeField] UIStats UI;
    [SerializeField] UICoins coins;
    [SerializeField] UIItem equippableItemPrefab;
    [SerializeField] UIItem spellItemPrefab;
    [SerializeField] UIItem stackableItemPrefab;
    [Header("UI")]
    public Transform InventoryTransform;
    [SerializeField] TextMeshProUGUI goldUI;
    public Dictionary<string, List<UIItem>> UIInventory = new Dictionary<string, List<UIItem>>();
    [Header("Scrolling")]
    [SerializeField] Transform topHiddenGroup;
    [SerializeField] Transform botHiddenGroup;
    [SerializeField] GameObject upArrow;
    [SerializeField] GameObject downArrow;
    bool topActive;
    bool botActive;
    List<UIItem> HiddenItems = new List<UIItem>();
    public bool merging;
    public bool upgrading;
    public MergeConsumableItem mergeItem;
    public Action OnUpgrade;
    public int MaxWeight => RPGUtils.Step(Brain.PlayerStatus.power, 3, 10) + 30;
    public float weight;
    bool overWeight;
    public float WeightPercentage => ((weight / MaxWeight) * 100);


    public void CreateUIItem(Item item)
    {
        if (item.Stacks) AddToStack(item);
        else CreateStack(item);
    }
    public int ItemCount()
    {
        int count = 0;
        foreach(List<UIItem> item in UIInventory.Values)
        {
            for (int i = 0; i < item.Count; i++) count++;
        }
        return count;
    }
    bool AddToStack(Item item)
    {
        int amountToAdd = item.CurrentStacks;  //Tooth 1/3
        if (UIInventory.ContainsKey(item.Name))
        {
            for (int i = 0; i < UIInventory[item.Name].Count; i++)
            {
                UIItem existing = UIInventory[item.Name][i]; //Tooth 2/3
                while (amountToAdd > 0) //1
                {
                    if (existing.currentStack < existing.maxStack) //2 < 3
                    {
                        existing.currentStack++; //2 -> 3
                        existing.item.CurrentStacks++; //2 -> 3
                        existing.UpdateInfo(); //UI update
                        existing.AddStack(); //Anim
                        item.CurrentStacks--; //Tooth = 0/3
                        amountToAdd--;
                    }
                    else break;
                }
            }
            if (amountToAdd > 0)
            {
                UIItem newItem = CreateInstance(item);
                newItem.location = UILocation.Inventory;
                newItem.Initialize(Brain, item);
                UIInventory[item.Name].Add(newItem);
                if (ItemCount() >= maxItems)
                {
                    if (topActive && botActive || botActive) newItem.transform.SetParent(botHiddenGroup);
                    else
                    {
                        newItem.transform.SetParent(InventoryTransform);
                        ShoveDown();
                    }
                }
            }
            return true;
        }
        else
        {
            CreateStack(item);
            return true;
        }
    }
    void RemoveFromStack(UIItem item, bool destroy, bool whole)
    {
        List<UIItem> stack = UIInventory[item.Name];
        if (whole)
        {
            stack.Remove(item);
            if(stack.Count == 0) UIInventory.Remove(item.Name);
            CheckOrder();
            if (destroy) Destroy(item.gameObject);
        }
        else
        {
            if (item.currentStack == 1)
            {
                stack.Remove(item);
                if (stack.Count == 0) UIInventory.Remove(item.Name);
                CheckOrder();
                if (destroy)
                {
                    Destroy(item.gameObject);
                    if (!merging) Brain.PlayerInventoryUIManager.ClearInfo();
                }
            }
            else
            {
                item.currentStack--;
                item.item.CurrentStacks--;
                item.UpdateInfo();
                item.Click();
            }
        }
    }
    UIItem CreateInstance(Item item)
    {
        UIItem uIItem;
        if (item.Equippable) uIItem = Instantiate(equippableItemPrefab, InventoryTransform);
        else if (item.Type == ItemType.Spell) uIItem = Instantiate(spellItemPrefab, InventoryTransform);
        else uIItem = Instantiate(stackableItemPrefab, InventoryTransform);
        return uIItem;
    }
    void CreateStack(Item item) //Health Potion 1/3
    {
        UIItem newItem = CreateInstance(item);
        newItem.location = UILocation.Inventory;
        newItem.Initialize(Brain, item);
        if (UIInventory.ContainsKey(item.Name)) UIInventory[item.Name].Add(newItem);
        else
        {
            List<UIItem> newList = new List<UIItem>() { newItem };
            UIInventory.Add(item.Name, newList);
            if (ItemCount() >= maxItems)
            {
                if (topActive && botActive || botActive) newItem.transform.SetParent(botHiddenGroup);
                else
                {
                    newItem.transform.SetParent(InventoryTransform);
                    ShoveDown();
                }
            }
        }
    }
    public bool AddUIItem(UIItem item)
    {
        if (item.stacks)
        {
            if (AddToStack(item.item)) item.garbage = true; 
        }
        else AddToInventory(item);
        AdjustWeight(item.item.LB);
        return true;
    }
    void AddToInventory(UIItem item)
    {
        if (UIInventory.ContainsKey(item.item.Name)) UIInventory[item.item.Name].Add(item);
        else
        {
            List<UIItem> newList = new List<UIItem> { item };
            UIInventory.Add(item.item.Name, newList);
        }
        item.location = UILocation.Inventory;
        if (ItemCount() > maxItems)
        {
            if (topActive && botActive || botActive) item.transform.SetParent(botHiddenGroup);
            else
            {
                item.transform.SetParent(InventoryTransform);
                ShoveDown();
            }
        }
        else item.transform.SetParent(InventoryTransform);
    }
    public bool CanAdd(ItemSO item) { return true; }
    public void RemoveUIItem(UIItem item, bool destroy, bool wholeStack)
    {
        if (wholeStack && item.stacks) AdjustWeight(-item.item.LB * item.currentStack);
        else AdjustWeight(-item.item.LB);
        if (item.stacks)
            RemoveFromStack(item, destroy, wholeStack);
        else
        {
            if (UIInventory[item.item.Name].Count > 1) UIInventory[item.item.Name].Remove(item);
            else UIInventory.Remove(item.item.Name);
            CheckOrder();
            if (destroy) Destroy(item.gameObject);
        }
    }
    public void EquipItem(UIItem item)
    {
        if (UIInventory[item.item.Name].Count > 1) UIInventory[item.item.Name].Remove(item);
        else UIInventory.Remove(item.item.Name);
        CheckOrder();
    }
    public void UnequipItem(UIItem item)
    {
        AddToInventory(item);
    }
    public void BeginSelecting(MergeConsumableItem item)
    {
        merging = true;
        mergeItem = item;
        item.UI.merging = true;
        item.UI.Click();
        item.UI.boxSprite.color = Color.green;
    }
    public void ChooseUpgrade(UIItem item)
    {
        if (item.equippable)
        {
            UIEquippableItem itemUI = item as UIEquippableItem;
            itemUI.UpgradeItem(1);

            item.merging = false;

            upgrading = false;
            OnUpgrade?.Invoke();
            SoundManager.Instance.PlaySound("End", SoundType.Navigation, 1f, true);
        }
        else
        {
            SoundManager.Instance.PlaySound("Cant", SoundType.Interaction, 1f, true);
            Brain.GeneratePulse(.3f);
        }
    }
    public void MergeItem(UIItem item)
    {
        if (mergeItem.CanMerge(item))
        {
            mergeItem.Merge(item);
            item.merging = false;
            RemoveUIItem(mergeItem.UI, true, false);
            CancelSelecting();
        }
        else
        {
            SoundManager.Instance.PlaySound("Cant", SoundType.Interaction, 1f, true);
            Brain.GeneratePulse(.3f);
        }
    } 
    public void CancelSelecting()
    {
        merging = false;
        mergeItem.UI.merging = false;
        mergeItem.merging = false;
        mergeItem.UI.boxSprite.color = Color.white;
        mergeItem.UI.Click();
        mergeItem = null;
        SoundManager.Instance.PlaySound("End", SoundType.Navigation, 1f, true);
    }
    public UIItem SellItem(UIItem item)
    {
        UIItem sold = null;
        if (item.stacks)
        {
            if (item.currentStack > 1)
            {
                int tempValue = item.item.SellValue;
                Item copy = ItemFactory.CreateNewItem(item.item.data);
                sold = CreateInstance(copy);
                sold.Initialize(Brain, copy);
                if (item.item.Discounted) sold.item.AddDiscount();
                sold.item.SellValue = tempValue;
                item.UpdateInfo();
            }
            else sold = item;
        }
        else sold = item;
        RemoveUIItem(item, false, false);
        sold.location = UILocation.Shop;
        Item soldItem = item.item;
        AddGold(item.item.SellValue);
        return sold;
    }
    public bool BuyItem(UIItem item, int price)
    {
        if (AddUIItem(item))
        {
            Item boughtItem = item.item;
            SpendGold(price);
            return true;
        }
        else return false;
    }
    public override void AddItem(ItemSO data, out Item item)
    {
        item = null;
        item = ItemFactory.CreateNewItem(data);
        if (item == null) return;
        CreateUIItem(item);
        AdjustWeight(item.LB);
    }
    public override void AddGold(int amount)
    {
        gold += amount;
        UpdateCoinUI( true);
    }
    public bool SpendGold(int amount)
    {
        if (gold < amount) return false;
        else
        {
            gold -= amount;
            UpdateCoinUI(false);
            return true;
        }
    }
    public void UpdateCoinUI(bool adding)
    {
        goldUI.text = $"{gold}";
        if (adding) coins.Add();
        else coins.Remove();
    }
    public void AdjustWeight(float amount)
    {
        weight += amount;
        UI.UpdateWeight();
    }
    void CheckOrder()
    {
        if (botHiddenGroup.childCount > 0)
        {
            Transform newItem = botHiddenGroup.GetChild(0);
            newItem.SetParent(InventoryTransform);
            if (botHiddenGroup.childCount == 0)
            {
                botActive = false;
                downArrow.SetActive(false);
            }
        }
        else if (topHiddenGroup.childCount > 0)
        {
            Transform newItem = topHiddenGroup.GetChild(0);
            newItem.SetParent(InventoryTransform);
            newItem.SetAsFirstSibling();
            if (topHiddenGroup.childCount == 0)
            {
                topActive = false;
                upArrow.SetActive(false);
            }
        }
    }
    public void OnScroll(PointerEventData eventData)
    {
        if (ItemCount() <= 10) return;

        if (eventData.scrollDelta.y > 0 && topHiddenGroup.childCount > 0) ScrollUp();
        else if (eventData.scrollDelta.y < 0 && botHiddenGroup.childCount > 0) ScrollDown();
    }
    public void ScrollUp()
    {
        Transform newItem = topHiddenGroup.GetChild(0);
        newItem.SetParent(InventoryTransform);
        newItem.SetSiblingIndex(0);
        ShoveDown();
        if (topHiddenGroup.childCount == 0)
        {
            topActive = false;
            upArrow.SetActive(false);
        }
    }
    public void ScrollDown()
    {
        Transform newItem = botHiddenGroup.GetChild(0);
        newItem.SetParent(InventoryTransform);
        ShoveUp();
        if (botHiddenGroup.childCount == 0)
        {
            botActive = false;
            downArrow.SetActive(false);
        }
    }
    void ShoveUp()
    {
        //Hide first item
        Transform firstItem = InventoryTransform.GetChild(0);
        firstItem.SetParent(topHiddenGroup);
        firstItem.SetAsFirstSibling();
        //Reveal UpArrow
        if (!topActive)
        {
            upArrow.SetActive(true);
            topActive = true;
        }
    }
    void ShoveDown()
    {
        //Hide last item
        Transform lastItem = InventoryTransform.GetChild(InventoryTransform.childCount - 1);
        lastItem.SetParent(botHiddenGroup);
        lastItem.SetAsFirstSibling();
        //Reveal DownArrow
        if (!botActive)
        {
            downArrow.SetActive(true);
            botActive = true;
        }
    }
}
