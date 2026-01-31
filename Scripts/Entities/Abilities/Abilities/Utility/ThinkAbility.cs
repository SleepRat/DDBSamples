using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThinkAbility : ActiveAbility
{
    public ThinkAbility(ActiveAbilitySO data, Entity host) : base(data, host)
    {
    }

    public override void Perform()
    {
        SoundManager.Instance.PlaySound("Buff", SoundType.Magic, 1, true);
        host.Abilities.CastSpell(Visual, host.position, host.TelegraphTransform, trackTarget, out AbilityVisual _);
        host.Abilities.NewTurn();
    }
}
