using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MergedContainer : Container
{
    [SerializeField] ParticleSystem ParticleSystem;
    [SerializeField] Sprite[] skullSprites;
    public bool onlyLoot;
    bool originalIsCorpse = true;
    int currentSkulls = 0;

    public List<Container> containers = new List<Container>();
    public List<Entity> corpsePile = new List<Entity>();

    protected override void Initialize(){}

    public void CreateEntityContainer(Container original, Entity mergedEntity)
    {
        gold += original.gold;
        EntityInventory otherInventory = mergedEntity.Inventory;
        if (otherInventory is NPCInventory npc && npc.lucky) lucky = true;
        if (original.lucky) lucky = true;
        gold += otherInventory.gold;
        if(original is DroppedLootContainer)
            SR.sprite = skullSprites[0];
        else SR.sprite = original.SR.sprite;
        if (original is DeadEntityContainer originalEntity)
        {
            originalIsCorpse = false;
            corpsePile.Add(originalEntity.identity);
            currentSkulls++;
            SR.sprite = skullSprites[currentSkulls];
        }
        animator.SetTrigger(AddHash);
        corpsePile.Add(mergedEntity);
        foreach (Item item in original.items)
            items.Add(item);
        foreach (Item item in otherInventory.items)
            items.Add(item);
    }
    public void MergeEntities(Entity entity)
    {
        isLooted = false;
        this.enabled = true;
        ParticleSystem.Play();
        animator.SetTrigger(AddHash);
        EntityInventory otherInventory = entity.Inventory;
        if (otherInventory is NPCInventory npc && npc.lucky) lucky = true;
        gold += otherInventory.gold;
        currentSkulls++;
        currentSkulls = Mathf.Min(currentSkulls, skullSprites.Length-1);
        if (!originalIsCorpse)
            SR.sprite = skullSprites[currentSkulls];
        corpsePile.Add(entity);
        foreach (Item item in otherInventory.items)
            items.Add(item);
        if (gold > 0 || items.Count > 0)
        {
            this.gameObject.layer = LayerMask.NameToLayer("Interactable");
            SR.color = Color.white;
        }
    }
    protected override void ExitContainer()
    {
        if (isOpen)
        {
            if (!isLooted)
            {
                isOpen = false;
                if (lootboxUI != null && lootboxUI.isOpen) lootboxUI.CloseUI();
            }
            else
            {
                isOpen = false;
                this.gameObject.layer = LayerMask.NameToLayer("DeadEntity");
                SR.color = Color.gray;
                if (lootboxUI != null && lootboxUI.isOpen) lootboxUI.CloseUI();
            }
        }
    }
    public override void AddDroppedLoot(Item item, UIItem UIitem)
    {
        if (isLooted) { SR.color = Color.white; this.gameObject.layer = LayerMask.NameToLayer("Interactable"); }
        base.AddDroppedLoot(item, UIitem);
    }
    public override bool BlockPlayer() { return false; }
}
