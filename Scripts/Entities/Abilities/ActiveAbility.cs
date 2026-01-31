using UnityEngine;
public abstract class ActiveAbility
{
    public Entity host;
    public UIActiveAbility UI;
    public AbilityVisual Visual;
    public UIStatusEffectSO StatusEffectSO;
    public string Name;
    public string SoundName;
    public SoundType SoundType;
    public string Description;
    public Sprite icon;
    public Sprite costIcon;
    public int cost;
    public BarType costType;
    public int range;
    public int originalCoolDown;
    public int currentCoolDown;
    public int cooldown;
    public bool toggles;
    public bool projectile;
    public bool affectsBow;
    public bool displayingArea;
    public DisplayType displayType;
    public bool needsLOS;
    public bool needsTargeting;
    public bool needsTarget;
    public bool trackTarget;
    public bool targetAllies;
    public bool ignoreVisual;
    protected bool isPlayer;


    public ActiveAbility(ActiveAbilitySO data, Entity host) 
    {
        this.host = host;
        Visual = data.Visual;
        ignoreVisual = data.ignoreVisual;
        StatusEffectSO = data.StatusEffectSO;
        Name = data.Name;
        SoundName = data.SoundName;
        SoundType = data.SoundType;
        Description = data.Description;
        icon = data.icon;
        cost = data.cost;
        costType = data.costType;
        projectile = data.projectile;
        toggles = data.toggles;
        originalCoolDown = data.coolDown;
        affectsBow = data.affectsBow;
        range = data.range;
        needsLOS = data.needsLOS;
        displayType = data.displayType;
        trackTarget = data.trackTarget;
        needsTargeting = data.needsTargeting;
        needsTarget = data.needsTarget;
        targetAllies = data.targetAllies;
        currentCoolDown = originalCoolDown;
        isPlayer = host is PlayerEntity;
    }
    public virtual void Cast()
    {
        if (needsTargeting && !displayingArea)
        {
            if (toggles)
            {
                ToggleAbility toggle = (ToggleAbility)this;
                if (toggle.toggledOn) { toggle.Toggle(); return; }
            } 
            host.Targeting.BeginAbilityTargeting(this, affectsBow);
            displayingArea = true;
            host.Abilities.displayingAbility = true;
            return;
        }
        cooldown = currentCoolDown;
        host.Abilities.SpendAbility(this);
        Perform();
        if (cooldown > 0)
        {
            if (UI != null) UI.ToggleColors();
            if (needsTargeting)
            {
                host.Abilities.ClearAttackArea();
                displayingArea = false;
            }
        }
        else if (needsTargeting && !host.Abilities.CanAffordAbility(this, false))
        {
            host.Abilities.ClearAttackArea();
            displayingArea = false;
        }
        if (costType == BarType.Stamina) host.TryEndTurn();
    }
    public virtual void Cast(Vector2 targetPos, out Entity target)
    {
        target = null;
        CollisionCheck.Entity(targetPos, out Entity _target);
        target = _target;
        Transform targetTransform;
        if (isPlayer && target == null && needsTarget) return;
        if (trackTarget && target != null) targetTransform = target.TelegraphTransform;
        else targetTransform = GameManager.Instance.AbilitiesGroup;
        if (needsTargeting && !displayingArea)
        {
            if (!isPlayer)
            {
                host.Abilities.DisplayAttackArea(targetPos, displayType, targetTransform, trackTarget);
                host.Abilities.CastTelegraph(Visual,true, targetPos, targetTransform, trackTarget, out AbilityVisual _);
            }
            else host.Abilities.DisplayAttackArea(targetPos, displayType);
            displayingArea = true;
            host.Abilities.displayingAbility = true;
            return;
        }
        Perform(targetPos, target);
        if (!ignoreVisual)
        {
            if (projectile && target != null) host.Abilities.CastProjectile(Visual, target);
            else host.Abilities.CastSpell(Visual, targetPos, targetTransform, trackTarget, out AbilityVisual _);
        }
        Cast();
    }
    public virtual void Perform() { }
    public virtual void Perform(Vector2 targetPos, Entity target) { }
    public virtual bool CanCast(PlayerEntity player) { return true; }
    public virtual void CancelAbility() { }
}
