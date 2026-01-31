using UnityEngine;

public class HeavySwingAbility : BuffAbility
{
    PlayerEntity player;
    int attackIncrease;
    public HeavySwingAbility(BuffAbilitySO data, Entity host) : base(data, host) { player = (PlayerEntity)host; }
    public override bool CanCast(PlayerEntity player)
    {
        if (!player.Equipment.mainSet) return false;
        if (host.Equipment.mainHand != null && host.Equipment.mainHand.WeaponType == WeaponType.Melee) return true;
        return false;
    }
    public override void Cast()
    {
        if (host.Equipment.weaponType != WeaponType.Melee || !host.Equipment.mainSet) 
        {
            SoundManager.Instance.PlaySound("Cant", SoundType.Interaction, 1f, true);
            player.GeneratePulse(.3f);
            return;
        }
        base.Cast();
    }
    public override void Perform()
    {
        turnTimer = 0;
        host.OnDeath += Expire;
        player.OnNewTurn += Decrement;
        attackIncrease = host.Stats.power;
        host.Combat.meleeBuff += attackIncrease;
        host.Combat.CreateDamagePackage();
        host.StatusEffects.OnWeaponAffectingStatusChange?.Invoke();
        host.Abilities.CastSpell(Visual, host.position, host.TelegraphTransform, trackTarget, out AbilityVisual _);
        player.Stats.AddGenericEffectUI(StatusEffectSO, duration);
        SoundManager.Instance.PlaySound("Buff", SoundType.Magic, 1f, true);
        //Debug.Log($"Heavy Swing activated, should see +{attackIncrease} on attacks");
    }
    public override void Decrement() 
    {
        turnTimer++;
        if (turnTimer >= duration)
            Expire();
    }
    public override void Expire()
    {
        player.OnNewTurn -= Decrement;
        host.OnDeath -= Expire;
        host.Combat.meleeBuff -= attackIncrease;
        host.Combat.CreateDamagePackage();
        host.StatusEffects.OnWeaponAffectingStatusChange?.Invoke();
    }
    public override bool Prerequisites(Entity target) { return true; }
}
