using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class EntityCombat : MonoBehaviour
{
    public Entity Brain;
    public Transform ArrowPosition;
    public Transform[] ReceivedArrowPositions;
    public Transform ReceivedArrowHeadshot;
    public Transform WandPosition;
    public Transform ReceivedWandPosition;
    public List<Entity> targetList;
    public DamagePackage DamagePackage = null;
    protected Entity target;
    public int totalHits;
    protected int currentHits;
    public DamagePackage AbilityPackage = null;
    [Range(0, 1)]
    public float FistAccuracyModifier = .75f;
    [Range(0, 1)]
    public float MeleeAccuracyModifier = .5f;
    [Range(0, 1)]
    public float BowAccuracyModifier = .25f;
    [Range(0, 1)]
    public float WandAccuracyModifier = 0f;
    public bool isAttacking;
    protected Vector2Int attackRange;
    public int meleeBuff;
    public int meleeDebuff;
    public int rangeBuff;
    public int rangeDebuff;
    protected Vector2Int abilityAttackRange;
    public int abilityBuff;
    public int abilityDebuff;
    public int effectBuff;
    public int effectDebuff;
    int attackContextModifier;
    protected List<ElementStatus> alteredElements = new List<ElementStatus>();
    public int abilityEffectBuff;
    public int abilityEffectDebuff;
    protected WeaponItem weapon;
    protected WeaponType weaponType;
    protected SubWeaponType subWeaponType;
    bool bowAbility;
    AbilityVisual bowAbilityVisual;
    protected int WeaponMeleeHash = Animator.StringToHash("WeaponMelee");
    protected int LungeHash = Animator.StringToHash("Lunge");
    protected int WeaponBowHash = Animator.StringToHash("WeaponBow");
    protected int WeaponWandHash = Animator.StringToHash("WeaponWand");
    protected int WeaponFistHash = Animator.StringToHash("FistMelee");
    protected int AbilityHash = Animator.StringToHash("AbilityCast");
    public Action OnAttack; //Used for abilities that detect when an attack is used
    public Action OnRangedAttack; //Used for abilities that detect when a ranged attack is used
    public Action OnAbility;
    Queue<DamagePackage> abilityQueue = new Queue<DamagePackage>();

    private void Start() => Brain.Stats.OnCoreStatChange += UpdateDamagePackage;
    private void OnDestroy() => Brain.Stats.OnCoreStatChange -= UpdateDamagePackage;

    public virtual void Attack(Entity target) //Sends Animation Data to Brain.Renderer
    {
        this.target = target;
        isAttacking = true;
        targetList.Clear();
        Vector2 targetPos = target.position;
        GridDirection targetdirection = GridDirections.GetDirection(Brain.position, target.position);
        PrepareDamage(target);
        Vector2 gridDir = AttackDirectionInteger(targetdirection);
        switch (weaponType)
        {
            case WeaponType.Melee:
                Brain.Renderer.AttackAnimation(WeaponMeleeHash, new Vector2(gridDir.x, gridDir.y));
                break;
            case WeaponType.Ranged:
                if (subWeaponType == SubWeaponType.Bow)
                {
                    Brain.Renderer.AttackAnimation(WeaponBowHash, new Vector2(gridDir.x, gridDir.y));
                    FireProjectile(target, ArrowPosition.position);
                    SoundManager.Instance.PlaySound("Arrow", SoundType.Combat, 1, true);
                }
                else
                {
                    Brain.Renderer.AttackAnimation(WeaponWandHash, new Vector2(gridDir.x, gridDir.y));
                    FireProjectile(target, WandPosition.position);
                    SoundManager.Instance.PlaySound("Wand", SoundType.Combat, 1, true);
                }
                break;
            case WeaponType.Fist:
                Brain.Renderer.AttackAnimation(WeaponFistHash, new Vector2(gridDir.x, gridDir.y));
                break;
        }
        OnAttack?.Invoke();
    }
    public void LungeAttack(Entity target)
    {
        this.target = target;
        isAttacking = true;
        targetList.Clear();
        Vector2 targetPos = target.position;
        GridDirection targetdirection = GridDirections.GetDirection(Brain.position, target.position);
        PrepareDamage(target);
        Vector2 gridDir = AttackDirectionInteger(targetdirection);
        switch (weaponType)
        {
            case WeaponType.Melee:
                Brain.Renderer.AttackAnimation(LungeHash, new Vector2(gridDir.x, gridDir.y));
                break;
            case WeaponType.Fist:
                Brain.Renderer.AttackAnimation(WeaponFistHash, new Vector2(gridDir.x, gridDir.y));
                break;
        }
        OnAttack?.Invoke();
    }
    public virtual void BowAbilityAttack(Entity target, AbilityVisual visual) //Sends Animation Data to Brain.Renderer
    {
        this.target = target;
        isAttacking = true;
        targetList.Clear();
        Vector2 targetPos = target.position;
        GridDirection targetdirection = GridDirections.GetDirection(Brain.position, target.position);
        PrepareDamage(target);
        Vector2 gridDir = AttackDirectionInteger(targetdirection);
        Brain.Renderer.AttackAnimation(WeaponBowHash, new Vector2(gridDir.x, gridDir.y));
        bowAbility = true;
        bowAbilityVisual = visual;

        AbilityVisual instance = Instantiate(visual, ArrowPosition.position, Quaternion.identity, transform);
        instance.host = Brain;
        instance.SendVisual(target);
        SoundManager.Instance.PlaySound("Arrow", SoundType.Combat, 1, true);
        OnRangedAttack?.Invoke();
        OnAttack?.Invoke();
    }
    public virtual void AbilityAttack(DamageAbility ability, Entity target)
    {
        if (target == null) return;
        isAttacking = true;
        Vector2 targetPos = target.position;
        GridDirection targetdirection = GridDirections.GetDirection(Brain.position, target.position);
        CreateAbilityDamagePackage(ability);
        Vector2 gridDir = AttackDirectionInteger(targetdirection);
        if (!ability.affectsBow) Brain.Renderer.AttackAnimation(AbilityHash, new Vector2(gridDir.x, gridDir.y));
        OnAbility?.Invoke();
    }
    protected int Accuracy(float modifier, int value) { return Mathf.CeilToInt(value * modifier); } //Multiplies value and rounds up to int
    void UpdateDamagePackage(StatType stat)
    {
        if(DamagePackage != null) CreateDamagePackage();
    }
    public void PrepareDamage(Entity target) //Assigns AttackValue and EffectValue. Will create a package if its null
    {
        if (DamagePackage == null) CreateDamagePackage();
        Vector2Int aRangeMinMax = new Vector2Int(attackRange.x, attackRange.y);
        int aChoice = UnityEngine.Random.Range(aRangeMinMax.x, aRangeMinMax.y + 1);
        AbilityOverrides();
        if (Brain is PlayerEntity && RPGUtils.RollD100(Brain.Stats.CritChance)) DamagePackage.Crit = true;
        else DamagePackage.Crit = false;
        DamagePackage.AttackValue = aChoice;
        
        void AbilityOverrides()
        {
            if (target.Stats.HasTrait(Trait.Marked))
            {
                aChoice = attackRange.y;
                target.StatusEffects.RemoveTraitEffect(Trait.Marked);
            }
        }
    }
    public virtual void CreateDamagePackage() //Scans Host Equipment for weapon, defaults to fist if they dont have weapon.
    {
        EntityStatus s = Brain.Stats;
        AttackType type = AttackType.Physical;
        if (Brain.Equipment != null && Brain.Equipment.equippedWeapon != null)
        {
            weapon = Brain.Equipment.equippedWeapon;
            type = weapon.AttackType;
            weaponType = weapon.WeaponType;
            subWeaponType = weapon.SubWeaponType;
            string sound = "";
            switch (subWeaponType)
            {
                case SubWeaponType.Sword: sound = "Melee"; break;
                case SubWeaponType.Dagger: sound = "Melee"; break;
                case SubWeaponType.Staff: sound = "Staff"; break;
                case SubWeaponType.Bow: sound = "Range"; break;
                case SubWeaponType.Wand: sound = "Range"; break;
                case SubWeaponType.Fist: sound = "Fist"; break;
            }
            attackRange = GetDamageRange(weapon);
            DamagePackage = new DamagePackage(Brain, type, weaponType, attackRange.y, false, weapon.Elements, sound);
        }
        else //Use Fists
        {
            weapon = null;
            weaponType = WeaponType.Fist;
            List<ElementStatus> temp = new List<ElementStatus>();
            int fistPower = RPGUtils.Step(s.power, 2, 1) + s.fistDamage;
            attackRange = new Vector2Int(Accuracy(FistAccuracyModifier, fistPower) - meleeDebuff, fistPower + meleeBuff);
            DamagePackage = new DamagePackage(Brain, type, weaponType, attackRange.y, false, temp, "Fist");
        }
    }
    public virtual Vector2Int GetDamageRange(WeaponItem weapon)
    {
        EntityStatus s = Brain.Stats;
        WeaponType type = weapon.WeaponType;
        SubWeaponType subWeaponType = weapon.SubWeaponType;
        int original = weapon.AttackValue;
        Vector2Int AV = Vector2Int.zero;
        int EVBonus = 0;
        if (Brain.Stats.HasEffect(StatusEffect.Debilitated))
        {
            switch (type)
            {
                case WeaponType.Melee:
                    if (weapon.SubWeaponType == SubWeaponType.Sword) AV = new Vector2Int(Accuracy(MeleeAccuracyModifier, original), original);
                    else AV = new Vector2Int(Accuracy(MeleeAccuracyModifier, original), original);
                    EVBonus += s.precision;
                    break;
                case WeaponType.Ranged:
                    if (subWeaponType == SubWeaponType.Bow)
                    {
                        AV = new Vector2Int(Accuracy(BowAccuracyModifier, original), original);
                        EVBonus += s.precision;
                    }
                    else //Is a wand
                    {
                        AV = new Vector2Int(1, original);
                        EVBonus += s.precision + s.focus;
                    }
                    break;
                case WeaponType.Fist:
                    AV = new Vector2Int(Accuracy(FistAccuracyModifier, s.fistDamage), s.fistDamage);
                    break;
            }
        }
        else //Normal weapon stats
        {
            int damageScale = 0;
            switch (type)
            {
                case WeaponType.Melee:
                    damageScale = original + RPGUtils.Step(s.power, 2, 1);
                    if (subWeaponType == SubWeaponType.Dagger)
                    {
                        damageScale += RPGUtils.Step(s.precision, 2, 1);
                        AV = new Vector2Int(Accuracy(MeleeAccuracyModifier, damageScale), damageScale);
                    }
                    else if (subWeaponType == SubWeaponType.Staff) 
                    {
                        damageScale += RPGUtils.Step(s.focus, 2, 1);
                        AV = new Vector2Int(Accuracy(MeleeAccuracyModifier, damageScale), damageScale);
                    }
                    else 
                    {
                        AV = new Vector2Int(Accuracy(MeleeAccuracyModifier, damageScale), damageScale);
                    }
                    EVBonus += RPGUtils.Step(s.precision, 2, 5) + RPGUtils.Step(s.focus, 2, 5);
                    break;
                case WeaponType.Ranged: 
                    damageScale = original + RPGUtils.Step(s.precision, 2, 1);
                    if (subWeaponType == SubWeaponType.Bow)
                    {
                        AV = new Vector2Int(Accuracy(BowAccuracyModifier, damageScale), damageScale);
                    }
                    else
                    {
                        damageScale += RPGUtils.Step(s.focus, 2, 1);
                        AV = new Vector2Int(1, damageScale);
                    }
                    break;
                default:
                    break;
            }
            EVBonus += RPGUtils.Step(s.precision, 2, 3) + RPGUtils.Step(s.focus, 2, 5);
            AV.x -= DebuffContext(type);
            AV.y += BuffContext(type);
        }
        weapon.currentAV = AV;
        if(weapon.Elements.Count > 0)
        {
            foreach(ElementStatus status in weapon.Elements) status.chance = status.baseChance + EVBonus;
        }
        return AV;
    }
    protected int BuffContext(WeaponType type)
    {
        int buff = 0;
        switch (type)
        {
            case WeaponType.Melee: buff += meleeBuff; break;
            case WeaponType.Ranged: buff += rangeBuff; break;
            case WeaponType.Fist: buff += meleeBuff; break;
            case WeaponType.Spell: buff += abilityBuff; break;
        }
        return buff;
    }
    protected int DebuffContext(WeaponType type)
    {
        int debuff = 0;
        switch (type)
        {
            case WeaponType.Melee: debuff -= meleeDebuff; break;
            case WeaponType.Ranged: debuff -= rangeDebuff; break;
            case WeaponType.Fist: debuff -= meleeDebuff; break;
            case WeaponType.Spell: debuff -= abilityDebuff; break;
        }
        return debuff;
    }
    public virtual void CreateAbilityDamagePackage(DamageAbility ability)
    {
        EntityStatus s = Brain.Stats;
        alteredElements.Clear();
        abilityAttackRange = new Vector2Int(Accuracy(1, ability.attackValue) - abilityDebuff, ability.attackValue + RPGUtils.Step(s.focus, 2, 1) + abilityBuff);
        int aChoice = UnityEngine.Random.Range(abilityAttackRange.x, abilityAttackRange.y + 1);
        foreach (ElementStatus status in ability.elements)
        {
            int statSteps = RPGUtils.Step(s.focus, 2, 5) + RPGUtils.Step(s.precision, 2, 3);
            int abilityEffectChance = status.baseChance + statSteps + abilityEffectBuff - abilityEffectDebuff;
            alteredElements.Add(new ElementStatus(status.element, status.duration, abilityEffectChance));
        }
        AbilityPackage = new DamagePackage(Brain, ability.attackType, ability.weaponType, aChoice, true, alteredElements, "");
        if (Brain.HasPassive(Passive.SpellShock))
        {
            if (RPGUtils.RollD100(Brain.Stats.CritChance))
            {
                AbilityPackage.AttackValue = abilityAttackRange.y * 2;
                AbilityPackage.Crit = true;
            }
        }
        else AbilityPackage.Crit = false;
        abilityQueue.Enqueue(AbilityPackage);
    }
    public Vector2 GetAbilityRange(ActiveAbility ability)
    {
        EntityStatus s = Brain.Stats;
        Vector2 AV = Vector2.zero;
        if (ability is DamageAbility damage)
        {
            AV = new Vector2Int(Accuracy(1, damage.attackValue), damage.attackValue + RPGUtils.Step(s.focus, 2, 1) + abilityBuff);
            if(damage.elements.Count > 0)
            {
                for (int e = 0; e < damage.elements.Count; e++)
                {
                    ElementStatus status = damage.elements[e];
                    status.chance = status.baseChance + RPGUtils.Step(s.focus, 2, 5) + RPGUtils.Step(s.precision, 2, 3);
                }
            }
        }
        return AV;
    }
    public virtual void SendDamage() //Called by Animation Trigger in attack animation
    {
        target.Stats.ReceiveDamage(DamagePackage, out _);
        if (totalHits > 0)
        {
            totalHits--;
            if (bowAbility) BowAbilityAttack(target, bowAbilityVisual);
            else Attack(target);
        }
        if (bowAbility)
        {
            CreateDamagePackage();
            bowAbility = false;
            bowAbilityVisual = null;
        }
        isAttacking = false;
    }
    public virtual void SendAbilityDamage(Entity target) //Called by Animation Trigger in ability animation
    {
        isAttacking = false;
        if (abilityQueue.Count > 0)
        {
            DamagePackage package = abilityQueue.Dequeue();
            target.Stats.ReceiveDamage(package, out _);
        }
        else Debug.LogWarning($"{Brain.Name} {Brain.ID} Failed to SendAbilityDamage, ability queue mustve been null");
    }
    public virtual void FireProjectile(Entity target, Vector2 startPos)
    {
        Projectile instance = Instantiate(weapon.Projectile, startPos, Quaternion.identity);
        instance.Fire(Brain, target);
        OnRangedAttack?.Invoke();
    }
    public Vector2 AttackDirectionInteger(GridDirection direction) //Assigns a GridDirection to relative Vector2
    {
        switch (direction) 
        {
            case GridDirection.North: return Vector2.up;
            case GridDirection.East: return Vector2.right;
            case GridDirection.South: return Vector2.down;
            case GridDirection.West: return Vector2.left;
            case GridDirection.NorthEast: return new Vector2(1,1);
            case GridDirection.NorthWest: return new Vector2(-1, 1);
            case GridDirection.SouthEast: return new Vector2(1, -1);
            case GridDirection.SouthWest: return new Vector2(-1, -1);
            default: return Vector2.zero;
        }
    }
}
public class DamagePackage
{
    public Entity Sender;
    public AttackType AttackType;
    public WeaponType WeaponType;
    public int AttackValue;
    public bool Spell;
    public string soundName;
    public List<ElementStatus> ElementStatus = new List<ElementStatus>();
    public bool Crit;

    public DamagePackage(Entity Sender, AttackType AttackType, WeaponType WeaponType, int AttackValue, bool Spell, List<ElementStatus> ElementStatus, string soundName)
    {
        this.Sender = Sender;
        this.AttackType = AttackType;
        this.WeaponType = WeaponType;
        this.AttackValue = AttackValue;
        this.ElementStatus = ElementStatus;
        this.soundName = soundName;
        this.Spell = Spell;
    }
}
