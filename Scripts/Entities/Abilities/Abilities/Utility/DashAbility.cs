using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DashAbility : ActiveAbility
{
    public DashAbility(ActiveAbilitySO data, Entity host) : base(data, host) { }

    public override void Perform()
    {
        SoundManager.Instance.PlaySound("Buff", SoundType.Magic, 1, true);
        host.Abilities.CastSpell(Visual, host.position, host.TelegraphTransform, trackTarget, out AbilityVisual _);
        host.Movement.dashing = true;
        host.Movement.OnMove += Deactivate;
    }
    void Deactivate()
    {
        host.Movement.dashing = false;
        host.Movement.OnMove -= Deactivate;
    }
}
