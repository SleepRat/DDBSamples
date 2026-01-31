using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class Entity : MonoBehaviour
{
    public CreatureType CreatureType;
    public string Name;
    public int ID;
    public int level;
    [Header("References")]
    public EntityActions Actions;
    public EntityInventory Inventory;
    public EntityEquipment Equipment;
    public EntityTargeting Targeting;
    public EntityStatus Stats;
    public EntityStatusEffects StatusEffects;
    public Navigator Navigator;
    public EntityMovement Movement;
    public EntityRenderer Renderer;
    public EntityCombat Combat;
    public EntityAbilities Abilities;
    public EntityDialogue Dialogue;
    public DeadEntityContainer deadEntityPrefab;
    public MergedContainer mergedContainerPrefab;
    public Collider2D Collider;
    public Transform TelegraphTransform;
    [Header("Status")]
    public Vector2 position;
    public Passive currentPassives;
    public bool dead;
    public bool fell;
    public bool visible;
    public bool endTurn;
    public bool processing;
    public bool canAttackDiagonally;
    [Header("Summon")]
    public Entity master;
    public bool summoned;
    public int summonedID;
    public int summonCount;

    protected int DeathHash = Animator.StringToHash("Death");
    protected int FallHash = Animator.StringToHash("Fall");
    protected int UnsummonHash = Animator.StringToHash("Unsummon");

    public Action OnDeath; //Targeter, ToggleAbilities, BuffAbilities
    public Action<Entity> DeclareIdentity;

    private void OnDestroy() => Stats.OnDeath -= Die;
    public virtual void Initialize()
    {
        position = transform.position;
        ID = GameManager.GetID();
        Stats.OnDeath += Die;
        Stats.Initialize();
        FloorMap.FloorTiles[position].AddTileEffect(TileEffect.Entity);
        QueueManager.Instance.Entities.Add(this);
        GetVision();
    }
    public virtual void NewTurn()
    {
        endTurn = false;
        if (Stats.StaminaBar != null) Stats.GainStamina(1, false);
        if(Stats.ManaBar != null) Stats.GainMana(Stats.ManaRegen, false);
        if(Abilities != null) Abilities.NewTurn();
    }
    public abstract void GetVision();
    
    public virtual void Die()
    {
        if (this == null) return;
        QueueManager.Instance.RemoveFromQueue(this);
        endTurn = true;
        Collider.enabled = false;
        FloorMap.FloorTiles[position].RemoveTileEffect(TileEffect.Entity);
        dead = true;
        Stats.OnDeath -= Die;
        Stats.SpendStamina(Stats.maxStamina);
        if(Stats.ManaBar != null) Stats.SpendMana(Stats.maxMana);
        DeclareIdentity?.Invoke(this);
        OnDeath?.Invoke();
        Renderer.PartsAnimator.SetTrigger(DeathHash);
    }
    public virtual void Fall()
    {
        Renderer.PartsAnimator.SetTrigger(FallHash);
        SoundManager.Instance.PlaySound("Fall", SoundType.Navigation, 1, false);
        endTurn = true;
        Collider.enabled = false;
        dead = true;
        Stats.OnDeath -= Die;
        Stats.SpendStamina(Stats.maxStamina);
        if (Stats.ManaBar != null) Stats.SpendMana(Stats.maxMana);
        DeclareIdentity?.Invoke(this);
        OnDeath?.Invoke();
        QueueManager.Instance.RemoveFromQueue(this);
    }
    public virtual void TurnToLoot() //Called on death animation
    {
        SoundManager.Instance.PlaySound("Pop", SoundType.Combat, .7f, true);
        if (summoned) { Destroy(this.gameObject); return; }
        LayerMask mask = LayerMask.GetMask("Interactable");
        Collider2D hit = Physics2D.OverlapBox(position, new Vector2(.8f,.8f), 0, mask);
        Collider2D hitCorpse = Physics2D.OverlapBox(position, new Vector2(.8f, .8f), 0, LayerMask.GetMask("DeadEntity"));
        if (hit != null && hit.TryGetComponent<Container>(out Container container)) //Detects an interactable, checks for container
            CreateContainer(container);
        else if (hitCorpse && hitCorpse.TryGetComponent<Container>(out Container corpse)) //Looks for dead enemies
            CreateContainer(corpse);
        else //Nothing there, create new dead entity
        {
            DeadEntityContainer deadEntity = Instantiate(deadEntityPrefab, position, Quaternion.identity, GameManager.Instance.DeadEnemiesTransform);
            deadEntity.CreateContainer(this);
        }
        Destroy(this.gameObject);
    }
    public virtual void DestroyObject()
    {
        Destroy(this.gameObject);
    }
    protected void CreateContainer(Container container)
    {
        if (container is CorpseContainer corpse) corpse.AddEnemyLoot(this);
        else if (container is DeadEntityContainer deadEntity)
        {
            MergedContainer merged = Instantiate(mergedContainerPrefab, position, Quaternion.identity, FloorGenerator.Instance.ExtraGroup);
            merged.CreateEntityContainer(container, this);
            Destroy(deadEntity.gameObject);
        }
        else if (container is MergedContainer mergedContainer)
            mergedContainer.MergeEntities(this);
    }
    public abstract void TryEndTurn();
    public abstract void Alert(Entity entity);
    public virtual void AddPassive(Passive passive) => currentPassives |= passive;
    public virtual void RemovePassive(Passive passive) => currentPassives &= ~passive;
    public virtual bool HasPassive(Passive passive) { return (currentPassives & passive) != 0; }
}
