using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StrainAbility : ActiveAbility
{
    public StrainAbility(ActiveAbilitySO data, Entity host) : base(data, host) { }

    public override bool CanCast(PlayerEntity player)
    {
        return player.Stats.stamina < player.Stats.maxStamina;
    }
    public override void Cast()
    {
        if (!CanCast((PlayerEntity)host))
        {
            SoundManager.Instance.PlaySound("Cant", SoundType.Interaction, 1f, true);
            PlayerEntity player = host as PlayerEntity;
            player.GeneratePulse(.3f);
            player.Stats.StaminaBar.CantFlash();
            return;
        }
        base.Cast();
    }
    public override void Perform()
    {
        //Dont let player cast if CantCast ^
        SoundManager.Instance.PlaySound("Buff", SoundType.Magic, 1, true);
        host.Abilities.CastSpell(Visual, host.position, host.TelegraphTransform, trackTarget, out AbilityVisual _);
        host.Stats.GainStamina(1, true);
    }
}
