using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public abstract class Container : MonoBehaviour, IInteractable
{
    public UILootBox LootWindowPrefab;
    public Animator animator;
    public SpriteRenderer SR;
    [Header("Items")]
    public bool interactBounce;
    public List<Item> items = new List<Item>();
    public LootTable possibleItems;
    public Vector2Int minMaxItems = new Vector2Int(1, 1);
    public bool isLooted;
    [Header("Coinage")]
    public Vector2Int minMaxGold;
    public int gold;

    protected bool isOpen;
    protected bool firstTime = true;
    protected UILootBox lootboxUI;

    protected PlayerEntity player;
    protected PlayerMovement movement;
    protected InputReader reader;
    protected int AddHash = Animator.StringToHash("Add");
    public bool lucky;


    private void Start() { Initialize(); }
    protected virtual void Initialize()
    {
        GetCoinage();
        PopulateItems();
    }
    protected void OnDestroy()
    {
        if (isOpen && movement != null)
            movement.OnMove -= EndInteraction;
    }
    protected virtual void GetCoinage()
    {
        gold = Random.Range(minMaxGold.x, minMaxGold.y + 1);
        if (RPGUtils.RollD100(GameManager.LuckStat))
        {
            gold += Random.Range(1, minMaxGold.y + 1);
            lucky = true;
        }
    }
    protected virtual void PopulateItems()
    {
        int amount = Random.Range(minMaxItems.x, minMaxItems.y + 1);
        if (RPGUtils.RollD100(GameManager.LuckStat))
        {
            lucky = true;
            amount += 1;
        }
        List<WeightedItem> possible = new List<WeightedItem>(possibleItems.Loot);
        int totalWeights = possible.Sum(item => item.weight);
        int randomWeight;
        int cumulative;
        if (possible.Count < amount) return;
        while (items.Count < amount)
        {
            cumulative = 0;
            randomWeight = Random.Range(0, totalWeights+1);
            foreach(WeightedItem item in possible)
            {
                cumulative += item.weight;
                if (randomWeight < cumulative)
                {
                    if (item.item is SpellItemSO spell && spell.spell != null) items.Add(ItemFactory.CreateSpellItem(spell.spell, spell));
                    else items.Add(ItemFactory.CreateNewItem(item.item));
                    possible.Remove(item);
                    totalWeights = possible.Sum(item => item.weight);
                    break;
                }
            }
        }        
    }
    public virtual void Interact(PlayerEntity entity)
    {
        if (!isLooted && !isOpen && entity.Stats.SpendStamina(1))
        {
            player = entity;
            if (gold > 0)
            {
                entity.Inventory.AddGold(gold);
                gold = 0;
            }
            if (lucky)
            {
                player.PlayerRenderer.PlayLuckEffect();
                lucky = false;
            }
            if (items.Count > 0)
            {
                Vector2 chestPosition = transform.position;
                Vector2 Position = player.PlayerInventoryUIManager.UIPositions.FindPosition(player.position, chestPosition);
                if (Position == Vector2.zero) Position = Vector2.right;
                lootboxUI = Instantiate(LootWindowPrefab, Position, Quaternion.identity, player.PlayerInventoryUIManager.LootWindows);
                movement = player.GetComponent<PlayerMovement>();
                reader = player.GetComponent<InputReader>();
                movement.OnMove += EndInteraction;
                OpenContainer();
                SoundManager.Instance.PlaySound("Loot", SoundType.Interaction, 1f, true);
            }
            else
            {
                SoundManager.Instance.PlaySound("Coin", SoundType.Interaction, 1f, true);
                isLooted = true;
                isOpen = true;
                if (interactBounce) animator.SetTrigger(AddHash);
                ExitContainer();
            }
            player.TryEndTurn();
        }
        else if (isOpen) { EndInteraction(); }
    }
    protected virtual void OpenContainer()
    {
        if (items.Count > 0)
        {
            isOpen = true;
            SoundManager.Instance.PlaySound("Loot", SoundType.Interaction, 1f, true);
            lootboxUI.PopulateUI(this, player);
        }
    }
    protected abstract void ExitContainer();
    public virtual void EndInteraction()
    {
        if (player != null)
        {
            reader.ActiveInteraction = null;
            movement.OnMove -= EndInteraction;
            ExitContainer();
            player = null;
        }
    }
    public virtual void AddDroppedLoot(Item item, UIItem UIitem)
    {
        if (isLooted) 
        { 
            isLooted = false; 
            this.enabled = true; 
        }
        items.Add(item);
        animator.SetTrigger(AddHash);
        if (lootboxUI != null && lootboxUI.isOpen) lootboxUI.AddItem(UIitem);
        else Destroy(UIitem.gameObject);
    }

    public abstract bool BlockPlayer();
}
[System.Serializable]
public class WeightedItem
{
    [SerializeField] string name;
    public ItemSO item;
    public int weight;
}
