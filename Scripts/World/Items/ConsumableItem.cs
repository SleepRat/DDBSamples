
public abstract class ConsumableItem : Item
{
    public BarType statBar;
    public StatType statType;
    public ConsumableType consumableType;
    public int points;
    public bool food;
    public float hunger;
    public bool eat;
    public bool drink;
    protected AbilityVisual visual;
    public ConsumableItem(ConsumableItemSO data) : base(data)
    {
        Description = data.ExtraDescription;
        statBar = data.statBar;
        statType = data.statType;
        consumableType = data.consumableType;
        points = data.points;
        visual = data.visual;
        food = data.food;
        eat = data.eat;
        drink = data.drink;
        hunger = data.hunger;
    }
    public abstract void Consume(PlayerEntity player);
    public abstract bool CanConsume(Entity host);
}
