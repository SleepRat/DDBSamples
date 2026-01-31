using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public abstract class NPCEntity : Entity, IHoverable
{
    [Header("NPC References")]
    public NPCFOV FOV;
    public StateMachine StateMachine;
    [Header("Debug")]
    public bool enableDebug;
    protected bool innateDebug;
    public bool DisplayFOV;
    public GameObject visionTile;
    protected Transform visionGroup = null;
    [Header("Vision")]
    public List<Vector2> visibleTiles;
    public List<Entity> nearbyEnemies = new List<Entity>();
    public List<Entity> trackedTargets = new List<Entity>();
    public List<Entity> nearbyFriends = new List<Entity>();
    public LinkedList<RecognizedEntity> investigations = new LinkedList<RecognizedEntity>();
    public int currentInvestigations;
    public Dictionary<Entity, RecognizedEntity> recognizedEntities = new Dictionary<Entity, RecognizedEntity>();
    public Action<Entity> OnLostTarget;
    [Header("NPC Side Stats")]
    public bool initialized;
    public float attackRange;
    public int preferredRange;
    public int XP;
    public int idleChance = 10;
    public NPCEntity leader;
    public NPCState states;
    public NPCTrait traits;
    bool metPlayer;

    public override void Initialize()
    {
        innateDebug = enableDebug;
        neutralColor = CreatureType == CreatureType.Enemy ? Color.yellow : Color.green;
        Renderer.UpdateColor(neutralColor);
        if (enableDebug)
        {
            GameObject vg = new GameObject($"-----{this} FOV-----");
            vg.transform.SetParent(GameManager.Instance.DebugGroup);
            visionGroup = vg.transform;
        }
        Navigator.CreateWeightMap();
        base.Initialize();
        if (CreatureType == CreatureType.Enemy)
        {
            if (Stats is NPCStatus stats) stats.FloorStatScale();
        }
        if (Abilities != null) Abilities.Initialize();
        if(!GameManager.VisibleTiles.Contains(position)) Renderer.UpdateVisibility(false);
        if(!recognizedEntities.ContainsKey(GameManager.playerEntity)) FormRelationship(GameManager.playerEntity);
        if (summoned) InitializeSummon();
        this.name = $"{Name} {ID}";
        if (GameManager.Instance.displayTutTips) Stats.TutorialPrep();
        StateMachine.Initialize();
        initialized = true;
    }
    protected virtual void InitializeSummon()
    {
        if (GameManager.VisibleTiles.Contains(position)) visible = true;
        XP = 0;
        Inventory.gold = 0;
        Inventory.items.Clear();
        if (HasNPCTrait(NPCTrait.Follower)) RemoveNPCTrait(NPCTrait.Follower);
    }
    public override void NewTurn()
    {
        if (CreatureType == CreatureType.Ally)
        {
            if (!GameManager.playerEntity.enemySpotted && nearbyEnemies.Count == 0) { Movement.movementCost = 0; }
            else { Movement.movementCost = 1; }
            while (summonedID > master.summonCount) { summonedID--; }
        }
        else { Movement.movementCost = 1; }
        base.NewTurn();
        StateMachine.Run();
    }
    public void SpendTurn()
    {
        if (dead) return;
        GetVision();
    }
    public override void GetVision()
    {
        if (dead) return;
        nearbyEnemies.Clear();
        nearbyFriends.Clear();
        visibleTiles.Clear();
        visibleTiles = FOV.ProcessFov();
        if (summoned)
        {
            List<Vector2> masterVision = null;
            if (master is NPCEntity npc) masterVision = npc.visibleTiles;
            else if (master is PlayerEntity player) masterVision = GameManager.VisibleTiles;

            foreach (Vector2 visible in masterVision)
                if (!visibleTiles.Contains(visible))
                    visibleTiles.Add(visible);
        }
        RemoveState(NPCState.SeesEnemy);
        RemoveState(NPCState.SeesFriend);
        foreach (Vector2 point in visibleTiles)
        {
            if (point == position) continue;
            if (CollisionCheck.Entity(point, out Entity hit))
            {
                if (hit == this) return;
                if (hit.dead) { PrintFOV(point, 0); continue; }
                if (!recognizedEntities.ContainsKey(hit))//Form a relationship with new entities
                {
                    FormRelationship(hit);
                    if(!recognizedEntities.ContainsKey(hit)) { Debug.Log($"{this} cant recognize {hit}, check relationships"); continue; }
                }
                RecognizedEntity recognized = recognizedEntities[hit];
                switch (recognized.status)
                {
                    case SocialStatus.Enemy:
                        EnemySpotted(hit);
                        PrintFOV(point, 1);
                        break;
                    case SocialStatus.Neutral:
                        PrintFOV(point, 2);
                        break;
                    case SocialStatus.Friend:
                        FriendSpotted(hit);
                        PrintFOV(point, 3);
                        break;
                }
            }
            else PrintFOV(point, 0);
        }
        if (trackedTargets.Count > 0) //1 targets //Why does this execute when empty?
        {
            for (int i = trackedTargets.Count - 1; i >= 0; i--) //start at trackedTargets[1]
            {
                List<Entity> list;
                CreatureType otherType = trackedTargets[i].CreatureType;
                if (otherType != CreatureType) //Tracking a different type
                {
                    if (CreatureType == CreatureType.Ally && otherType == CreatureType.Player) list = nearbyFriends;
                    else list = nearbyEnemies;
                }
                else list = nearbyFriends; //Of same type, must be a friend

                if (!list.Contains(trackedTargets[i])) OnLostTarget?.Invoke(trackedTargets[i]);
            }
        }
    }
    protected void FormRelationship(Entity entity) //Used to decide if visible entity is friendly or not
    {
        if (entity == this) return;
        if (entity.CreatureType == CreatureType || (CreatureType == CreatureType.Ally && entity.CreatureType == CreatureType.Player)) //If this entity is the same type
        {
            RecognizedEntity newEntity = new RecognizedEntity(entity);
            newEntity.status = SocialStatus.Friend;
            recognizedEntities.Add(entity, newEntity);
            entity.DeclareIdentity += RemoveRelationship;
        }
        else 
        {
            RecognizedEntity newEntity = new RecognizedEntity(entity);
            newEntity.status = SocialStatus.Enemy;
            recognizedEntities.Add(entity, newEntity);
            entity.DeclareIdentity += RemoveRelationship;
        }
    }
    public void RemoveRelationship(Entity entity)
    {
        if (recognizedEntities.ContainsKey(entity))
        {
            RecognizedEntity recognized = recognizedEntities[entity];
            if (recognized.status == SocialStatus.Friend && Dialogue != null && visible) Dialogue.PlayDialogue(TalkType.Death);
            else if (entity is PlayerEntity && Dialogue != null && visible) Dialogue.PlayDialogue(TalkType.Victory);
            entity.DeclareIdentity -= RemoveRelationship;
            recognizedEntities.Remove(entity);
            if (investigations.Contains(recognized))
            {
                investigations.Remove(recognized);
                currentInvestigations--;
            }
        }
    }
    public override void TryEndTurn()  { Stats.ApplyEffects(); }
    public override void Alert(Entity entity) //Triggered when we see an entity
    {
        if (!recognizedEntities.ContainsKey(entity))
        {
            FormRelationship(entity);
            if (!recognizedEntities.ContainsKey(entity)) { Debug.LogWarning($"{this} cant recognize {entity}, check relationships"); return; }
        }
        if (!visibleTiles.Contains(entity.position))
        {
            RecognizedEntity recognized = recognizedEntities[entity];
            Renderer.UpdateColor(Color.magenta);
            if (!investigations.Contains(recognized))
            {
                investigations.AddLast(recognized);
                currentInvestigations++;
            }
            if (entity is PlayerEntity player) player.ActivateCombatMode(); 
            return;
        }
        switch (recognizedEntities[entity].status)
        {
            case SocialStatus.Enemy:
                EnemySpotted(entity);
                break;
            case SocialStatus.Neutral:
                break;
            case SocialStatus.Friend:
                FriendSpotted(entity);
                break;
        }
    }
    public virtual void EnemySpotted(Entity entity)
    {
        RecognizedEntity recognized = recognizedEntities[entity];
        recognized.lastSeenPosition = entity.position;
        bool player = entity is PlayerEntity;
        if (!investigations.Contains(recognized)) { investigations.AddLast(recognized); currentInvestigations++; }
        if (player) Renderer.UpdateColor(Color.red);
        if (nearbyEnemies.Contains(entity)) return;
        AddState(NPCState.SeesEnemy);
        nearbyEnemies.Add(entity);
        if (!metPlayer && Dialogue != null) Dialogue.PlayDialogue(TalkType.Alert);
        if (player)
        {
            displayNotification = true;
            metPlayer = true;
        }
    }
    public virtual void FriendSpotted(Entity entity)
    {
        if (nearbyFriends.Contains(entity) || entity == this) return;
        AddState(NPCState.SeesFriend);
        nearbyFriends.Add(entity);
    }
    public bool SeesEnemy()
    {
        bool sees = false;
        if (nearbyEnemies.Count == 0) return false;
        foreach (Entity entity in nearbyEnemies)
        {
            if (visibleTiles.Contains(entity.position)) { sees = true; break; }
        }
        return sees;
    }
    public override void Die()
    {
        if (GameManager.Instance.displayTutTips)
        {
            TutorialManager.Instance.CheckBox(TutTip.Targeting, 1);
            TutorialManager.Instance.CheckBox(TutTip.KillCaster, 0);
        }
        SoundManager.Instance.PlaySound("Death", SoundType.Combat, 1, true);
        trackedTargets.Clear();
        if (leader != null) leader.RemoveNPCTrait(NPCTrait.Leader);
        base.Die();
        if (GameManager.playerEntity != null)
        {
            GameManager.playerEntity.XPBar.AddXP(XP);
            GameManager.playerEntity.FOV.RemoveEntity(this);
        }
    }

    public virtual void AddState(NPCState state) => states |= state;
    public virtual void RemoveState(NPCState state) => states &= ~state;
    public virtual bool HasState(NPCState state) { return (states & state) != 0; }
    public virtual void AddNPCTrait(NPCTrait trait) => traits |= trait;
    public virtual void RemoveNPCTrait(NPCTrait trait) => traits &= ~trait;
    public virtual bool HasNPCTrait(NPCTrait trait) { return (traits & trait) != 0; }

    public void OnPointerEnter(PointerEventData eventData) { HoverOn(); }
    public void OnPointerExit(PointerEventData eventData) { HoverOff(); }
    public void HoverOn()
    {
        if (visible) Stats.HealthBar.gameObject.SetActive(true);
    }
    public void HoverOff()
    {
        Stats.HealthBar.gameObject.SetActive(false);
    }
}

public class RecognizedEntity
{
    public Entity identity;
    public SocialStatus status;
    public Vector2 lastSeenPosition;

    public RecognizedEntity(Entity identity)
    {
        this.identity = identity;
    }
}

