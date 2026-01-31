using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MagicArrowAbility : DamageAbility
{
    PlayerEntity player;
    PlayerCombat combat;
    public MagicArrowAbility(DamageAbilitySO data, Entity host) : base(data, host) 
    {
        player = host as PlayerEntity;
        combat = player.Combat as PlayerCombat;
    }
    public override bool CanCast(PlayerEntity player)
    {
        if (!player.Equipment.mainSet && host.Equipment.bow != null) return true;
        else return false;
    }
    public override void Cast()
    {
        if (player.Equipment.mainSet || player.Equipment.bow == null)
        {
            SoundManager.Instance.PlaySound("Cant", SoundType.Interaction, 1f, true);
            player.GeneratePulse(.3f);
            return;
        }
        base.Cast();
        player.Equipment.RemovedWeapon += Cancel;
    }
    public override void Cast(Vector2 targetPos, out Entity target)
    {
        target = null;
        CollisionCheck.Entity(targetPos, out Entity _target);
        target = _target;
        if (target == null) return;
        base.Cast(targetPos, out target);
    }
    public override void Perform(Vector2 targetPos, Entity target)
    {
        if (target != null)
        {
            //combat.Attack(target);
            combat.BowAbilityAttack(target, Visual);
            combat.DamagePackage.AttackValue += host.Stats.focus;
            combat.DamagePackage.AttackType = AttackType.Hybrid;
        }
        SoundManager.Instance.PlaySound(SoundName, SoundType, 1f, true);
        player.Equipment.RemovedWeapon -= Cancel;
    }
    void Cancel()
    {
        player.Equipment.RemovedWeapon -= Cancel;
        player.PlayerTargeting.QuitAbilityTargeting();
    }
}
