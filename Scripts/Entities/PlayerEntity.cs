using Cinemachine;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerEntity : Entity
{
    [Header("Player References")]
    [SerializeField] Canvas PlayerUICanvas;
    public Minimap Minimap;
    public InputReader Input;
    public PlayerTargeting PlayerTargeting;
    public PlayerRenderer PlayerRenderer;
    public PlayerStatus PlayerStatus;
    public PlayerMovement PlayerMovement;
    public PlayerInventory PlayerInventory;
    public PlayerEquipment PlayerEquipment;
    public PlayerStarterKit StarterKit;
    public PlayerDialogue PlayerDialogue;
    public InventoryUIReferenceManager PlayerInventoryUIManager;
    public EXPBar XPBar;
    public PlayerFOV FOV;
    public CinemachineImpulseSource ImpulseSource; //Triggered in PlayerStatus on receiving damage and when making melee attack
    [Header("Debug")]
    [SerializeField] bool enableGodMode;
    public bool enableGhost;
    [Header("Start")]
    public StartClass Class;
    public Background Background;
    [SerializeField] int startGold;
    [Header("State")]
    [SerializeField] float turnDelay;
    public bool autoEnd = true;
    float currentTurnDelay = 0f;
    public int currentInteractions;
    public bool isShopping;
    public Keeper currentShop;
    public bool isTalking;
    public bool enemySpotted;
    public bool moved;
    public bool combatMode;
    public bool endingTurn;
    int combatTimer = 0;
    [Header("Resting")]
    public bool resting;
    [SerializeField] float restTimer;
    Coroutine restRoutine;

    public List<Entity> friendlyList = new List<Entity>();
    public Action OnNewTurn; 

    public override void Initialize()
    {
        FloorGenerator.Instance.Minimap = Minimap;
        FloorGenerator.Instance.CreateMiniMap();
        transform.position = FloorGenerator.Instance.start;
        PlayerUICanvas.renderMode = RenderMode.ScreenSpaceCamera;
        PlayerUICanvas.worldCamera = Camera.main;
        PlayerUICanvas.sortingLayerName = "PlayerUI";
        PlayerUICanvas.planeDistance = 9.7f;
        PlayerStatus stats = (PlayerStatus)Stats;
        if (enableGhost) { gameObject.layer = 0; GetComponent<Collider2D>().enabled = false; }
        Inventory.AddGold(startGold);
        Renderer.ChooseColor();
        stats.InitializeClass(Class, Background);
        if (enableGodMode) GodMode();
        XPBar.Initialize(Class);
        if (GameManager.Instance.displayTutTips)
        {
            FOV.playerLight.radius = 3;
            FOV.playerLight.intensity = 4;
        }
        base.Initialize();
        stats.UpdateStatUI();
        StarterKit.Initialize();
        GameManager.movesTillNextTurn = stats.maxStamina;
        Minimap.RegisterSpecial(MapTile.Player, this.gameObject);
        FOV.ResetLights();
        FloorGenerator floor = FloorGenerator.Instance;
        foreach (KeyValuePair<Vector2, LightSource> light in floor.LightSources)
        {
            FOV.lights.Add(light.Value);
        }
    }
    void GodMode()
    {
        Stats.maxHealth = 100;
        Stats.maxMana = 100;
        Stats.manaRegenBonus = 15;
        Stats.fistDamage = 15;
        Stats.power = 30;
        Stats.precision = 30;
        Stats.focus = 30;
        Stats.BaseDefense = 50;
        Stats.BaseMagDefense = 50;
        PlayerInventory inventory = (PlayerInventory)Inventory;
        inventory.AddGold(500);
    }
    public override void NewTurn()
    {
        PlayerInventoryUIManager.ChangeCombatColor(Color.yellow);
        base.NewTurn();
        if (!combatMode && (Stats.defenseBonus > 0 || Stats.magDefenseBonus > 0))
        {
            Stats.defenseBonus = 0;
            PlayerStatus.UpdateDefense();
            Stats.magDefenseBonus = 0;
            PlayerStatus.UpdateMagDefense();
        }
        else if (Stats.defenseBonus > 0 || Stats.magDefenseBonus > 0)
        {
            if (Stats.defenseBonus > 0)
            {
                Stats.defenseBonus--;
                PlayerStatus.UpdateDefense();
            }
            if (Stats.magDefenseBonus > 0)
            {
                Stats.magDefenseBonus--;
                PlayerStatus.UpdateDefense();
            }
        }
        if (moved)
        {
            FloorMap.CreateDjikstra(position);
            moved = false;
        }
        GameManager.Instance.ResetMoves();
        if (Targeting.locked) Targeting.DisplayWeaponLOS();
        OnNewTurn?.Invoke();
        if (resting)
        {
            if (enemySpotted) StopRest();
            else Rest();
        }
    }
    public override void GetVision() { FOV.ProcessTurn(); }
    public void EndTurn()
    {
        if (GameManager.gameState != GameState.Player) return;
        if (!combatMode) TurnRestorations();
        SoundManager.Instance.PlaySound("End", SoundType.Navigation, .5f, false);
        TurnOver();
    }
    public override void TryEndTurn() //Checks for end turn conditions and continues to next in Priority Queue if met
    {
        if (GameManager.gameState != GameState.Player) return;
        if (combatMode && !autoEnd) return;
        if (!combatMode) TurnRestorations();
        if (!endingTurn && (Stats.stamina <= 0 || (GameManager.movesTillNextTurn <= 0 && !enemySpotted) || endTurn)) TurnOver();
        else if (PlayerTargeting.locked && PlayerTargeting.IsTargetVisible()) Targeting.DisplayWeaponLOS();
    }
    void TurnRestorations()
    {
        if (PlayerStatus.defenseBonus > 0) PlayerStatus.defenseBonus--;
        if (PlayerStatus.magDefenseBonus > 0) PlayerStatus.magDefenseBonus--;
        PlayerStatus.UpdateDefense();
        PlayerStatus.UpdateMagDefense();
        if (summonCount > 0) QueueManager.Instance.ProcessTurn();
    }
    void TurnOver()
    {
        Stats.ApplyEffects();
        if (!enemySpotted) DecrementCombatMode();
        if (PlayerTargeting.locked && PlayerTargeting.IsTargetVisible()) Targeting.DisplayWeaponLOS();
        StartCoroutine(EndTurnDelay());
    }
    public void ForceStop() { Input.ForceStop(); }
    public void GeneratePulse(float force) //Screenshake
    {
        ImpulseSource.GenerateImpulse(force);
    }
    public void NewFloor() //Add to Queue then resets Minimap and FOV
    {
        FOV.ResetLights();
        QueueManager.Instance.Entities.Add(this);
        PlayerMovement.movementLog.Clear();
        FloorGenerator.Instance.CreateMiniMap();
        Minimap.RegisterSpecial(MapTile.Player, this.gameObject);
        FloorGenerator floor = FloorGenerator.Instance;
        DeactivateCombatMode();
        foreach(Transform child in TelegraphTransform) Destroy(child.gameObject);
        foreach (KeyValuePair<Vector2, LightSource> light in floor.LightSources)
        {
            FOV.lights.Add(light.Value);
        }
        FOV.ProcessTurn();
        PlayerInventoryUIManager.ClearInfo();
        Abilities.activeTraps.Clear();
    }
    public override void Die()
    {
        Input.DisableControls();
        enableGhost = true;
        FloorGenerator.Instance.ApplyLight(position, 1, FOV.playerLight.color);
        base.Die();
        QueueManager.Instance.PlayerDeath();
        SoundManager.Instance.PlaySound("Lose", SoundType.Navigation, .7f, true);
    }
    public override void Fall()
    {
        base.Fall();
        Input.DisableControls();
        enableGhost = true;
        FloorGenerator.Instance.ApplyLight(position, 1, FOV.playerLight.color);
    }
    public override void TurnToLoot()
    {
        base.TurnToLoot();
        UIManager.Instance.DeathMenu();
    }
    public override void DestroyObject()
    {
        base.DestroyObject();
        UIManager.Instance.DeathMenu();
        SoundManager.Instance.PlaySound("Pop", SoundType.Combat, .7f, true);
        SoundManager.Instance.PlaySound("Lose", SoundType.Navigation, .7f, true);
    }
    public void Rest()
    {
        if (resting && (PlayerStatus.hunger < PlayerStatus.Consumption || (PlayerStatus.health >= PlayerStatus.maxHealth && PlayerStatus.mana >= PlayerStatus.maxMana)))
        {
            StopRest();
            return;
        }
        if (enemySpotted || PlayerStatus.hunger < PlayerStatus.Consumption || (PlayerStatus.health >= PlayerStatus.maxHealth && PlayerStatus.mana >= PlayerStatus.maxMana))
        {
            SoundManager.Instance.PlaySound("Cant", SoundType.Interaction, 1f, true);
            GeneratePulse(.3f);
            Input.ForceStop();
            return;
        }
        resting = true;
        restRoutine = StartCoroutine(RestRoutine());
    }
    public void StopRest()
    {
        if (restRoutine != null) StopCoroutine(restRoutine);
        resting = false;
    }
    IEnumerator RestRoutine() 
    {
        Renderer.Rest();
        yield return new WaitForSeconds(1f);
        PlayerStatus.Consume();
        EndTurn();
    }
    public void ActivateCombatMode() //Triggered when an enemy is spotted
    {
        combatTimer = 1;
        if (resting) StopRest();
        if (combatMode) return;
        SoundManager.Instance.PlaySound("New", SoundType.Navigation, .5f, false);
        PlayerInventoryUIManager.DisplayCombatMode();
        GameManager.Instance.AdjustMoves(Stats.maxStamina - Stats.strain);
        if (GameManager.Instance.displayTips) TooltipManager.Instance.DisplayTip(Tip.Combat);
        currentTurnDelay = turnDelay;
        QueueManager.Instance.delayTurns = true;
        foreach (NPCEntity ally in Abilities.activeSummons)
        {
            ally.Navigator.following = false;
            ally.Movement.canSwap = false;
        }
        combatMode = true;
    }
    public void DecrementCombatMode()
    {
        if (!combatMode) return;
        combatTimer--;
        if(combatTimer == 0) DeactivateCombatMode();
    }
    public void DeactivateCombatMode()
    {
        combatTimer = 0;
        PlayerInventoryUIManager.HideCombatMode();
        currentTurnDelay = .03f;
        QueueManager.Instance.delayTurns = false;
        combatMode = false;
        
        foreach (NPCEntity ally in Abilities.activeSummons)
        {
            ally.Navigator.following = true;
            ally.Movement.canSwap = true;
        }
    }
    IEnumerator EndTurnDelay() //After not seeing an enemy for a couple turns, go back to free move
    {
        if (combatMode) PlayerInventoryUIManager.ChangeCombatColor(Color.red);
        endingTurn = true;
        Input.DisableControls();
        yield return new WaitForSeconds(currentTurnDelay);
        endingTurn = false;
        QueueManager.Instance.ProcessTurn();
    }
}
