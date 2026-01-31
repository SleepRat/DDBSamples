using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[System.Serializable]
public class ChestContainer : Container
{
    [Header("References")]
    [SerializeField] SpriteRenderer lidSR;
    [Header("Sprites")]
    [SerializeField] Sprite closedLid;
    [SerializeField] Sprite openLid;
    int openHash = Animator.StringToHash("Open");
    bool revealed;
    [SerializeField] int classItems;

    public override void Interact(PlayerEntity entity)
    {
        base.Interact(entity);
        if (!revealed)
        {
            entity.Minimap.RegisterSpecial(MapTile.Item, this.gameObject);
            revealed = true;
        }
    }
    protected override void PopulateItems()
    {
        int amount = Random.Range(minMaxItems.x, minMaxItems.y + 1);
        if (RPGUtils.RollD100(GameManager.LuckStat))
        {
            lucky = true;
            amount += 1;
        }
        List<WeightedItem> possible = new List<WeightedItem>(possibleItems.Loot);
        if (GameManager.playerEntity != null)
        {
            if (GameManager.playerEntity.Stats.HasTrait(Trait.ClassVoucher) && classItems > 0)
            {
                List<WeightedItem> possibleClassItems = new List<WeightedItem>();
                StartClass playerClass = CharacterCreationManager.playerClass;
                foreach (WeightedItem item in possible.Where(item => item.item.ClassType == playerClass)) possibleClassItems.Add(item);
                if (possibleClassItems.Count > classItems)
                {
                    RPGUtils.PickWeightedItems(possibleClassItems, classItems, items);
                    amount -= classItems;
                }
            }
        }
        if (amount > 0) RPGUtils.PickWeightedItems(possible, amount, items);
    }
    protected override void OpenContainer()
    {
        if (GameManager.Instance.displayTutTips) TutorialManager.Instance.CheckBox(TutTip.Chests, 0);
        lidSR.sprite = openLid;
        animator.SetTrigger(openHash);
        base.OpenContainer();
    }
    protected override void ExitContainer()
    {
        if (isOpen)
        {
            if (!isLooted)
            {
                isOpen = false;
                lidSR.sprite = closedLid;
                if (lootboxUI != null && lootboxUI.isOpen) lootboxUI.CloseUI();
            }
            else
            {
                isOpen = false;
                this.enabled = false;
                if (lootboxUI != null && lootboxUI.isOpen) lootboxUI.CloseUI();
            }
        }
    }
    public override void AddDroppedLoot(Item item, UIItem UIitem)
    {
        if(!isOpen) lidSR.sprite = closedLid;
        base.AddDroppedLoot(item, UIitem);
    }
    public override bool BlockPlayer() { return true; }
}

