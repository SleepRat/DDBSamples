using UnityEngine;

public class PlayerCombat : EntityCombat
{
    [SerializeField] float hitForce = .5f;


    public override void Attack(Entity target)
    {
        base.Attack(target);
        Brain.processing = true;
    }
    public override void SendDamage()
    {
        base.SendDamage();
        PlayerEntity player = (PlayerEntity)Brain;
        player.ImpulseSource.GenerateImpulse(hitForce);
        if (totalHits == 0)
        {
            Brain.processing = false;
            Brain.TryEndTurn();
        }
    }
    public override void SendAbilityDamage(Entity target)
    {
        base.SendAbilityDamage(target);
        PlayerEntity player = (PlayerEntity)Brain;
        player.ImpulseSource.GenerateImpulse(hitForce);
        Brain.TryEndTurn();
    }
    public override void FireProjectile(Entity target, Vector2 startPos)
    {
        base.FireProjectile(target, startPos);
        if (GameManager.Instance.displayTutTips) TutorialManager.Instance.CheckBox(TutTip.Targeting, 0);
    }
    public override Vector2Int GetDamageRange(WeaponItem weapon)
    {
        EntityStatus s = Brain.Stats;
        WeaponType type = weapon.WeaponType;
        SubWeaponType subWeaponType = weapon.SubWeaponType;
        int original = weapon.AttackValue;
        Vector2Int AV = Vector2Int.zero;
        int EVBonus = 0;
        if (Brain.Stats.HasEffect(StatusEffect.Debilitated)) //Make sure buff contexts are displayed after. Heavy Swing
        {
            switch (type)
            {
                case WeaponType.Melee:
                    if (weapon.SubWeaponType == SubWeaponType.Sword)
                    {
                        if (Brain.HasPassive(Passive.SwordTraining))
                        {
                            float bonus = MeleeAccuracyModifier + .25f;
                            AV = new Vector2Int(Accuracy(bonus, original), original);
                        }
                        else AV = new Vector2Int(Accuracy(MeleeAccuracyModifier, original), original);
                    }
                    else if (weapon.SubWeaponType == SubWeaponType.Dagger)
                    {
                        if (Brain.HasPassive(Passive.DaggerTraining))
                        {
                            float bonus = MeleeAccuracyModifier + .25f;
                            AV = new Vector2Int(Accuracy(bonus, original), original);
                        }
                        else AV = new Vector2Int(Accuracy(MeleeAccuracyModifier, original), original);
                    }
                    else if (weapon.SubWeaponType == SubWeaponType.Staff)
                    {
                        if (Brain.HasPassive(Passive.StaffTraining))
                        {
                            float bonus = MeleeAccuracyModifier + .25f;
                            AV = new Vector2Int(Accuracy(bonus, original), original);
                        }
                        else AV = new Vector2Int(Accuracy(MeleeAccuracyModifier, original), original);
                    }
                    else AV = new Vector2Int(Accuracy(MeleeAccuracyModifier, original), original);
                    break;
                case WeaponType.Ranged:
                    if (subWeaponType == SubWeaponType.Bow)
                    {
                        if (Brain.HasPassive(Passive.BowTraining))
                        {
                            float bonus = BowAccuracyModifier + .25f;
                            AV = new Vector2Int(Accuracy(bonus, original), original);
                        }
                        else AV = new Vector2Int(Accuracy(BowAccuracyModifier, original), original);
                    }
                    else //Is a wand
                    {
                        if (Brain.HasPassive(Passive.WandTraining))
                        {
                            float bonus = WandAccuracyModifier + .25f;
                            AV = new Vector2Int(Accuracy(bonus, original), original);
                        }
                        else AV = new Vector2Int(1, original);
                    }
                    break;
                case WeaponType.Fist:
                    AV = new Vector2Int(Accuracy(FistAccuracyModifier, s.fistDamage), s.fistDamage);
                    break;
            }
            EVBonus += RPGUtils.Step(s.precision, 2, 3) + RPGUtils.Step(s.precision, 2, 5);
            AV.x -= DebuffContext(type);
            AV.y += BuffContext(type);
        }
        else
        {
            int damageScale = 0;
            switch (type)
            {
                case WeaponType.Melee:
                    damageScale = original + RPGUtils.Step(s.power, 2, 1);
                    if (subWeaponType == SubWeaponType.Dagger)
                    {
                        damageScale += RPGUtils.Step(s.precision, 2, 1);
                        if (Brain.HasPassive(Passive.DaggerTraining))
                        {
                            float bonus = MeleeAccuracyModifier + .25f;
                            AV = new Vector2Int(Accuracy(bonus, damageScale), damageScale);
                        }
                        else AV = new Vector2Int(Accuracy(MeleeAccuracyModifier, damageScale), damageScale);
                    }
                    else if (subWeaponType == SubWeaponType.Staff)
                    {
                        damageScale += RPGUtils.Step(s.focus, 3, 1);
                        if (Brain.HasPassive(Passive.StaffTraining))
                        {
                            float bonus = MeleeAccuracyModifier + .25f;
                            AV = new Vector2Int(Accuracy(bonus, damageScale), damageScale);
                        }
                        else AV = new Vector2Int(Accuracy(MeleeAccuracyModifier, damageScale), damageScale);
                    }
                    else
                    {
                        if (Brain.HasPassive(Passive.SwordTraining))
                        {
                            float bonus = MeleeAccuracyModifier + .25f;
                            AV = new Vector2Int(Accuracy(bonus, damageScale), damageScale);
                        }
                        else AV = new Vector2Int(Accuracy(MeleeAccuracyModifier, damageScale), damageScale);
                    }
                    break;
                case WeaponType.Ranged:
                    damageScale = original + RPGUtils.Step(s.precision, 2, 1);
                    if (subWeaponType == SubWeaponType.Bow)
                    {
                        if (Brain.HasPassive(Passive.BowTraining))
                        {
                            float bonus = BowAccuracyModifier + .25f;
                            AV = new Vector2Int(Accuracy(bonus, damageScale), damageScale);
                        }
                        else AV = new Vector2Int(Accuracy(BowAccuracyModifier, damageScale), damageScale);
                    }
                    else
                    {
                        damageScale += RPGUtils.Step(s.focus, 3, 1);
                        if (Brain.HasPassive(Passive.WandTraining))
                        {
                            float bonus = WandAccuracyModifier + .25f;
                            AV = new Vector2Int(Accuracy(bonus, damageScale), damageScale);
                        }
                        else AV = new Vector2Int(Accuracy(WandAccuracyModifier, damageScale), damageScale);
                    }
                    break;
                default:
                    break;
            }
            EVBonus += RPGUtils.Step(s.precision, 2, 3) + RPGUtils.Step(s.precision, 2, 5);
            AV.x -= DebuffContext(type);
            AV.y += BuffContext(type);
        }
        weapon.currentAV = AV;
        if (weapon.Elements.Count > 0)
        {
            foreach (ElementStatus status in weapon.Elements) status.chance = status.baseChance + EVBonus;
        }
        return AV;
    }
}
